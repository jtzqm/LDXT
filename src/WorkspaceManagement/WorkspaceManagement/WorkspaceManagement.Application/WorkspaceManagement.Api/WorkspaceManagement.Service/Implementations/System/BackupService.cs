using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Service.Implementations.System
{
    public class BackupService : IBackupService
    {
        private readonly IBackupRepository _repository;

        public BackupService(IBackupRepository repository)
        {
            _repository = repository;
        }

        public BackupStatusDto GetStatus()
        {
            var files = _repository.ListBackups().ToList();
            return new BackupStatusDto
            {
                BackupDirectory = _repository.GetBackupDirectory(),
                DatabaseName = _repository.GetDatabaseName(),
                FileCount = files.Count,
                SchedulerEnabled = BackupConfig.IsSchedulerEnabled,
                IntervalHours = BackupConfig.IntervalHours,
                RetentionDays = BackupConfig.RetentionDays,
                LastBackupTime = files.OrderByDescending(f => f.CreatedAt).FirstOrDefault()?.CreatedAt,
                Message = BackupConfig.IsSchedulerEnabled
                    ? $"定时备份已开启，每 {BackupConfig.IntervalHours} 小时自动备份，保留最近 {BackupConfig.RetentionDays} 天"
                    : "定时备份未开启，可在环境变量中启用"
            };
        }

        public IEnumerable<BackupFileDto> ListBackups()
        {
            return _repository.ListBackups();
        }

        public Task<BackupOperationResult> CreateBackupAsync()
        {
            return _repository.CreateBackupAsync("manual");
        }

        public BackupOperationResult DeleteBackup(string fileName)
        {
            return _repository.DeleteBackup(fileName);
        }

        public string? GetBackupFilePath(string fileName)
        {
            return _repository.GetBackupFilePath(fileName);
        }

        public Task<BackupOperationResult> RestoreBackupAsync(RestoreBackupRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FileName))
            {
                return Task.FromResult(new BackupOperationResult { Success = false, Message = "请选择要恢复的备份文件" });
            }
            // 第三重保护：必须输入确认文本
            if (!string.Equals(request.ConfirmText?.Trim(), "RESTORE", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(new BackupOperationResult { Success = false, Message = "确认文本不正确，请输入 RESTORE（不区分大小写）" });
            }
            return _repository.RestoreBackupAsync(request.FileName);
        }
    }

    /// <summary>
    /// 定时备份配置：全部通过环境变量，两地脚本各自设置，代码不区分平台
    ///   WEN_BACKUP_AUTO=true/false     是否开启定时备份
    ///   WEN_BACKUP_INTERVAL_HOURS      备份间隔小时（默认 24）
    ///   WEN_BACKUP_RETENTION_DAYS      保留天数（默认 7，0 表示不清理）
    /// </summary>
    public static class BackupConfig
    {
        public static bool IsSchedulerEnabled
        {
            get
            {
                var value = Environment.GetEnvironmentVariable("WEN_BACKUP_AUTO");
                return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase)
                       || value == "1";
            }
        }

        public static int IntervalHours
        {
            get
            {
                return int.TryParse(Environment.GetEnvironmentVariable("WEN_BACKUP_INTERVAL_HOURS"), out var h) && h > 0
                    ? h : 24;
            }
        }

        public static int RetentionDays
        {
            get
            {
                return int.TryParse(Environment.GetEnvironmentVariable("WEN_BACKUP_RETENTION_DAYS"), out var d) && d >= 0
                    ? d : 7;
            }
        }
    }
}
