using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace WorkspaceManagement.Service.Implementations.System
{
    /// <summary>
    /// 定时备份后台服务：按 WEN_BACKUP_INTERVAL_HOURS 间隔自动备份，
    /// 并按 WEN_BACKUP_RETENTION_DAYS 清理过期的自动备份文件。
    /// 仅在 WEN_BACKUP_AUTO=true 时启用。
    /// </summary>
    public class BackupScheduler : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BackupScheduler> _logger;

        public BackupScheduler(IServiceProvider serviceProvider, ILogger<BackupScheduler> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!BackupConfig.IsSchedulerEnabled)
            {
                _logger.LogInformation("定时备份未启用（WEN_BACKUP_AUTO 未开启）");
                return;
            }

            _logger.LogInformation("定时备份已启动：间隔 {Interval} 小时，保留 {Days} 天",
                BackupConfig.IntervalHours, BackupConfig.RetentionDays);

            // 启动补备：服务若每天重启，PeriodicTimer 永远等不到第一次 tick，会导致从未备份。
            // 启动 2 分钟后检查一次：若最近一次备份距今已超过间隔（或从未备份），立即补备一次。
            try
            {
                await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
                await DoBackupAndCleanupAsync(onlyIfDue: true);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("定时备份已停止");
                return;
            }

            var delay = TimeSpan.FromHours(BackupConfig.IntervalHours);
            using var timer = new PeriodicTimer(delay);
            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    await DoBackupAndCleanupAsync(onlyIfDue: false);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("定时备份已停止");
            }
        }

        private async Task DoBackupAndCleanupAsync(bool onlyIfDue)
        {
            try
            {
                // 用作用域解析服务，避免单例持有 DbContext 相关依赖
                using var scope = _serviceProvider.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<IRepository.System.IBackupRepository>();

                if (onlyIfDue)
                {
                    var last = repo.ListBackups().OrderByDescending(f => f.CreatedAt).FirstOrDefault();
                    var due = last == null || (DateTime.Now - last.CreatedAt) >= TimeSpan.FromHours(BackupConfig.IntervalHours);
                    if (!due)
                    {
                        _logger.LogInformation("最近一次备份在 {Time}，尚未到期，跳过启动补备", last!.CreatedAt);
                        return;
                    }
                    _logger.LogInformation("启动补备：距上次备份已超过 {Hours} 小时（或从未备份），立即执行一次",
                        BackupConfig.IntervalHours);
                }

                var result = await repo.CreateBackupAsync("auto");
                if (result.Success)
                {
                    _logger.LogInformation("定时备份成功：{FileName}", result.FileName);
                }
                else
                {
                    _logger.LogWarning("定时备份失败：{Message}", result.Message);
                }

                CleanupExpired(repo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "定时备份执行异常");
            }
        }

        private void CleanupExpired(IRepository.System.IBackupRepository repo)
        {
            int retention = BackupConfig.RetentionDays;
            if (retention <= 0) return; // 0 表示不清理

            try
            {
                var dir = repo.GetBackupDirectory();
                var cutoff = DateTime.Now.AddDays(-retention);
                foreach (var file in Directory.GetFiles(dir, "*.dump"))
                {
                    var name = Path.GetFileName(file);
                    // 只清理自动备份，保留手动备份与恢复前快照
                    if (!Path.GetFileNameWithoutExtension(name).EndsWith("_auto", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // 优先用文件名里的时间戳（{db}_{yyyyMMdd_HHmmss}_{kind}.dump）判断年龄：
                    // Linux 下 CreationTime 在复制/恢复后会变化，不可靠；文件名时间才是备份真实生成时间。
                    DateTime created = TryParseTimestampFromName(name) ?? new FileInfo(file).LastWriteTime;
                    if (created < cutoff)
                    {
                        File.Delete(file);
                        _logger.LogInformation("清理过期备份：{FileName}", name);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "清理过期备份时出错");
            }
        }

        private static DateTime? TryParseTimestampFromName(string fileName)
        {
            // 形如 Wen.Workspace.multCompany_20261217_203000_auto.dump
            var name = Path.GetFileNameWithoutExtension(fileName);
            var parts = name.Split('_');
            if (parts.Length < 3) return null;
            string stamp = parts[parts.Length - 3] + "_" + parts[parts.Length - 2];
            if (DateTime.TryParseExact(stamp, "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            {
                return dt;
            }
            return null;
        }
    }
}
