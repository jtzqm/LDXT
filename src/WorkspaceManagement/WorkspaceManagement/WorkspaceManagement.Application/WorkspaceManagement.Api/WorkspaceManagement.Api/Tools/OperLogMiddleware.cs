using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using WorkspaceManagement.Models;
using WorkspaceManagement.SqlRepository;

namespace WorkspaceManagement.Api.Tools
{
    /// <summary>
    /// 操作审计中间件：对所有写操作（非 GET/HEAD/OPTIONS 的 /api 请求）落一条审计记录，
    /// 记录 谁 / 何时 / 调了哪个接口 / 来源 IP / HTTP 状态 / 耗时。
    /// 只记录元数据，不记录请求体，避免把密码、金额明细等敏感内容写进日志表。
    /// 审计写入失败只告警，绝不影响业务请求。
    /// </summary>
    public class OperLogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<OperLogMiddleware> _logger;

        public OperLogMiddleware(RequestDelegate next, ILogger<OperLogMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        private static bool ShouldLog(HttpRequest request)
        {
            if (!request.Path.StartsWithSegments("/api")) return false;
            if (HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method) || HttpMethods.IsOptions(request.Method))
                return false;
            if (request.Path.StartsWithSegments("/api/health")) return false;
            return true;
        }

        public async Task InvokeAsync(HttpContext context, WorkspaceDbContext db)
        {
            if (!ShouldLog(context.Request))
            {
                await _next(context);
                return;
            }

            var sw = Stopwatch.StartNew();
            try
            {
                await _next(context);
            }
            finally
            {
                sw.Stop();
                try
                {
                    string uidStr = context.User?.FindFirst("userId")?.Value ?? string.Empty;
                    if (!Guid.TryParse(uidStr, out _)) uidStr = string.Empty;

                    string userCode = context.User?.Identity?.Name ?? string.Empty;
                    string method = context.Request.Method;
                    string path = context.Request.Path.Value ?? string.Empty;
                    if (path.Length > 300) path = path.Substring(0, 300);
                    string ip = context.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
                    if (ip.Length > 64) ip = ip.Substring(0, 64);
                    int status = context.Response.StatusCode;
                    int elapsed = (int)sw.ElapsedMilliseconds;
                    // Npgsql 10 只接受 UTC 的 DateTime 参数；写入 timestamp 列时会按会话时区换算回本地时间
                    DateTime now = DateTime.UtcNow;

                    await db.Database.ExecuteSqlInterpolatedAsync($@"
INSERT INTO tb_sys_operlog (userid, usercode, method, path, ip, statuscode, elapsedms, createtime)
VALUES (CASE WHEN {uidStr} = '' THEN NULL ELSE CAST({uidStr} AS uuid) END,
        {userCode}, {method}, {path}, {ip}, {status}, {elapsed}, {now})");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "写入操作审计日志失败");
                }
            }
        }
    }
}
