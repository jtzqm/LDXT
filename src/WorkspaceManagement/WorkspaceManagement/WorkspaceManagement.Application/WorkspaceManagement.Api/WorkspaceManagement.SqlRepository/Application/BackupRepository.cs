using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models.Dtos;

namespace WorkspaceManagement.SqlRepository.Application
{
    /// <summary>
    /// 数据库备份仓储：PostgreSQL 版，使用 pg_dump / pg_restore 外部工具。
    /// 备份格式为 pg_dump 自定义格式(*.dump)，支持单文件完整恢复。
    /// 跨平台要点：连接信息与备份目录均通过环境变量注入，代码不判断操作系统。
    ///   WEN_BACKUP_DIR            备份目录（运行后端服务账户需有读写权限）
    ///   WEN_DB_NAME               数据库名（缺省时从连接串解析 Database）
    ///   WEN_DB_CONNECTION         Npgsql 连接串（用于解析 host/port/user/password/db）
    ///   WEN_PG_DUMP_PATH          pg_dump 可执行文件（缺省 pg_dump）
    ///   WEN_PG_RESTORE_PATH       pg_restore 可执行文件（缺省 pg_restore）
    /// 安全：密码通过 PGPASSWORD 环境变量传给工具，不进入命令行参数与日志。
    /// </summary>
    public class BackupRepository : IBackupRepository
    {
        private const int CommandTimeoutMs = 10 * 60 * 1000; // 备份/恢复可能较慢
        private const string BackupExtension = ".dump";

        public string GetBackupDirectory()
        {
            string? dir = Environment.GetEnvironmentVariable("WEN_BACKUP_DIR");
            if (string.IsNullOrWhiteSpace(dir))
            {
                dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "backups");
            }
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            return dir;
        }

        public string GetDatabaseName()
        {
            string? explicitName = Environment.GetEnvironmentVariable("WEN_DB_NAME");
            if (!string.IsNullOrWhiteSpace(explicitName)) return explicitName!;

            var parts = ParseConnectionString(GetConnectionString());
            if (parts.TryGetValue("database", out var db) && !string.IsNullOrWhiteSpace(db)) return db!;
            throw new InvalidOperationException("连接串中未包含数据库名，请设置 WEN_DB_NAME。");
        }

        public IEnumerable<BackupFileDto> ListBackups()
        {
            var dir = GetBackupDirectory();
            var result = new List<BackupFileDto>();
            foreach (var file in Directory.GetFiles(dir, "*" + BackupExtension))
            {
                var info = new FileInfo(file);
                result.Add(new BackupFileDto
                {
                    Name = info.Name,
                    SizeBytes = info.Length,
                    CreatedAt = info.CreationTime,
                    Kind = ParseKind(info.Name)
                });
            }
            return result.OrderByDescending(f => f.CreatedAt).ToList();
        }

        public async Task<BackupOperationResult> CreateBackupAsync(string kind)
        {
            try
            {
                var dir = GetBackupDirectory();
                var parts = ParseConnectionString(GetConnectionString());
                var db = GetDatabaseName();
                string safeKind = (kind == "auto" || kind == "safety") ? kind : "manual";
                string fileName = $"{SanitizeFileName(db)}_{DateTime.Now:yyyyMMdd_HHmmss}_{safeKind}{BackupExtension}";
                string fullPath = Path.Combine(dir, fileName);

                var args = new StringBuilder();
                args.Append("-Fc --no-owner --no-privileges ");
                AppendConnArgs(args, parts);
                // 注意：-f 的参数与库名之间必须有空格分隔，否则会拼成
                // -f "path""db"，pg_dump 会把库名吞进 -f 参数并回退到默认库导致备份失败。
                args.Append(" -f \"").Append(EscapeArg(fullPath)).Append("\" \"");
                args.Append(EscapeArg(db)).Append("\"");

                var result = await RunToolAsync(
                    Environment.GetEnvironmentVariable("WEN_PG_DUMP_PATH") ?? "pg_dump",
                    args.ToString(), parts);

                if (result.ExitCode != 0)
                {
                    return new BackupOperationResult { Success = false, Message = "备份失败：" + Truncate(result.Error) };
                }

                var info = new FileInfo(fullPath);
                return new BackupOperationResult
                {
                    Success = info.Exists && info.Length > 0,
                    Message = info.Exists && info.Length > 0 ? "备份创建成功" : "备份文件为空或不存在",
                    FileName = fileName
                };
            }
            catch (Exception ex)
            {
                return new BackupOperationResult { Success = false, Message = "备份失败：" + ex.Message };
            }
        }

        public BackupOperationResult DeleteBackup(string fileName)
        {
            var path = ResolveSafePath(fileName);
            if (path == null) return new BackupOperationResult { Success = false, Message = "文件名不合法" };
            try
            {
                if (File.Exists(path)) File.Delete(path);
                return new BackupOperationResult { Success = true, Message = "备份已删除" };
            }
            catch (Exception ex)
            {
                return new BackupOperationResult { Success = false, Message = "删除失败：" + ex.Message };
            }
        }

        public string? GetBackupFilePath(string fileName)
        {
            var path = ResolveSafePath(fileName);
            return path != null && File.Exists(path) ? path : null;
        }

        public async Task<BackupOperationResult> RestoreBackupAsync(string fileName)
        {
            var path = ResolveSafePath(fileName);
            if (path == null || !File.Exists(path))
                return new BackupOperationResult { Success = false, Message = "备份文件不存在" };

            // 恢复前自动生成当前库的安全快照（尽力而为）
            var snapshot = await CreateBackupAsync("safety");
            string snapshotNote = snapshot.Success
                ? $"恢复前已生成安全快照：{snapshot.FileName}。"
                : "警告：恢复前安全快照生成失败，但仍将继续恢复。";

            try
            {
                var parts = ParseConnectionString(GetConnectionString());
                var db = GetDatabaseName();
                var args = new StringBuilder();
                // --single-transaction：整次恢复在一个事务里完成，中途任何一步失败都会整体回滚，
                // 不会留下"一半旧表一半新表"的残库（原来的 --exit-on-error 不具备这个保证）。
                args.Append("--clean --if-exists --no-owner --no-privileges --single-transaction ");
                AppendConnArgs(args, parts);
                args.Append(" -d \"").Append(EscapeArg(db)).Append("\" \"").Append(EscapeArg(path)).Append("\"");

                var result = await RunToolAsync(
                    Environment.GetEnvironmentVariable("WEN_PG_RESTORE_PATH") ?? "pg_restore",
                    args.ToString(), parts);

                if (result.ExitCode != 0)
                    return new BackupOperationResult { Success = false, Message = snapshotNote + "恢复失败：" + Truncate(result.Error) };

                return new BackupOperationResult
                {
                    Success = true,
                    Message = snapshotNote + "数据库恢复成功，请重新登录。"
                };
            }
            catch (Exception ex)
            {
                return new BackupOperationResult { Success = false, Message = snapshotNote + "恢复失败：" + ex.Message };
            }
        }

        private static string GetConnectionString()
        {
            return Environment.GetEnvironmentVariable("WEN_DB_CONNECTION")
                   ?? WorkspaceDbContext.ConfiguredConnectionString
                   ?? throw new InvalidOperationException("未配置数据库连接串（WEN_DB_CONNECTION）。");
        }

        /// <summary>
        /// 解析 Npgsql 连接串为键值对（不区分大小写键，转小写）。
        /// </summary>
        private static Dictionary<string, string> ParseConnectionString(string conn)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(conn)) return dict;
            foreach (var raw in conn.Split(';'))
            {
                var seg = raw.Trim();
                if (seg.Length == 0) continue;
                int eq = seg.IndexOf('=');
                if (eq <= 0) continue;
                dict[seg.Substring(0, eq).Trim().ToLowerInvariant()] = seg.Substring(eq + 1).Trim();
            }
            return dict;
        }

        private static void AppendConnArgs(StringBuilder args, Dictionary<string, string> parts)
        {
            string host = parts.TryGetValue("host", out var h) && !string.IsNullOrWhiteSpace(h) ? h! : "localhost";
            string port = parts.TryGetValue("port", out var pt) && !string.IsNullOrWhiteSpace(pt) ? pt! : "5432";
            string user = parts.TryGetValue("username", out var u) ? u!
                        : parts.TryGetValue("user id", out var uid) ? uid! : "postgres";
            args.Append(" -h \"").Append(EscapeArg(host)).Append("\" -p ").Append(port)
                .Append(" -U \"").Append(EscapeArg(user)).Append("\"");
        }

        private struct ToolResult { public int ExitCode; public string Error; }

        /// <summary>
        /// 运行外部工具：异步读取 stdout/stderr（避免管道缓冲区写满导致死锁），
        /// 并用 CancellationToken 实现真正生效的超时（原实现先 ReadToEnd 再 WaitForExit(timeout)，
        /// 进程卡住时 ReadToEnd 会一直阻塞，超时永远不会触发）。
        /// </summary>
        private static async Task<ToolResult> RunToolAsync(string tool, string arguments, Dictionary<string, string> parts)
        {
            var psi = new ProcessStartInfo
            {
                FileName = tool,
                Arguments = arguments,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            // 密码只通过环境变量传递，避免出现在命令行/进程列表/日志
            if (parts.TryGetValue("password", out var pwd))
                psi.Environment["PGPASSWORD"] = pwd!;

            using var process = new Process { StartInfo = psi };
            if (!process.Start())
            {
                throw new InvalidOperationException($"无法启动 {tool}，请确认已安装 PostgreSQL 客户端工具(postgresql-client)。");
            }

            var stdoutTask = process.StandardOutput.ReadToEndAsync();
            var stderrTask = process.StandardError.ReadToEndAsync();

            using var cts = new CancellationTokenSource(CommandTimeoutMs);
            try
            {
                await process.WaitForExitAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                try { process.Kill(entireProcessTree: true); } catch { }
                return new ToolResult { ExitCode = -1, Error = "操作超时" };
            }

            string stderr = await stderrTask;
            await stdoutTask;
            return new ToolResult { ExitCode = process.ExitCode, Error = stderr.Trim() };
        }

        private static string EscapeArg(string value) => value.Replace("\"", "\\\"");

        private static string SanitizeFileName(string name)
        {
            foreach (var c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            return name;
        }

        private static string Truncate(string s) => s.Length > 500 ? s.Substring(0, 500) : s;

        private string? ResolveSafePath(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return null;
            if (Path.GetFileName(fileName) != fileName) return null;
            if (!fileName.EndsWith(BackupExtension, StringComparison.OrdinalIgnoreCase)) return null;
            var fullPath = Path.Combine(GetBackupDirectory(), fileName);
            var normalized = Path.GetFullPath(fullPath);
            var root = Path.GetFullPath(GetBackupDirectory());
            if (!normalized.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return null;
            return normalized;
        }

        private static string ParseKind(string fileName)
        {
            var nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            if (nameWithoutExt.EndsWith("_auto", StringComparison.OrdinalIgnoreCase)) return "auto";
            if (nameWithoutExt.EndsWith("_safety", StringComparison.OrdinalIgnoreCase)) return "safety";
            return "manual";
        }
    }
}
