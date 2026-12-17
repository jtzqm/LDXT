using Microsoft.AspNetCore.Authentication.JwtBearer;
using WorkspaceManagement.Models;

namespace WorkspaceManagement.Api.Tools
{
    public class JwtBearerEventsExtend : JwtBearerEvents
    {
        /// <summary>
        /// 附件（/uploadFiles/...）由浏览器直接打开（img / window.open），无法携带 Authorization 头，
        /// 因此仅对 /uploadFiles 路径允许从查询参数 access_token 读取令牌。
        /// </summary>
        public override Task MessageReceived(MessageReceivedContext context)
        {
            var path = context.HttpContext.Request.Path;
            if (path.StartsWithSegments("/uploadFiles"))
            {
                string? token = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                }
            }
            return Task.CompletedTask;
        }

        public override async Task Forbidden(ForbiddenContext context)
        {
            context.Response.StatusCode = 200;
            await context.Response.WriteAsJsonAsync(new ApiResult { Code = 403, Messages = "权限不足" });
        }

        public override async Task Challenge(JwtBearerChallengeContext context)
        {
            ApiResult rst = new ApiResult { Code = 401, Messages = "登录过期" };
            context.HandleResponse();
            await context.Response.WriteAsJsonAsync(rst);
        }
    }
}
