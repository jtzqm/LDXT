using System;

namespace WorkspaceManagement.Models.Dtos
{
    /// <summary>
    /// 备份文件信息
    /// </summary>
    public class BackupFileDto
    {
        public string Name { get; set; } = "";
        public long SizeBytes { get; set; }
        public string SizeText
        {
            get
            {
                if (SizeBytes < 1024) return SizeBytes + " B";
                if (SizeBytes < 1024 * 1024) return (SizeBytes / 1024.0).ToString("F1") + " KB";
                return (SizeBytes / 1024.0 / 1024.0).ToString("F1") + " MB";
            }
        }
        public DateTime CreatedAt { get; set; }
        /// <summary>
        /// 备份类型：manual=手动，auto=定时，safety=恢复前安全快照
        /// </summary>
        public string Kind { get; set; } = "manual";
        public string KindText
        {
            get
            {
                return Kind switch
                {
                    "auto" => "定时备份",
                    "safety" => "恢复前快照",
                    _ => "手动备份"
                };
            }
        }
    }

    /// <summary>
    /// 备份功能状态
    /// </summary>
    public class BackupStatusDto
    {
        public string BackupDirectory { get; set; } = "";
        public string DatabaseName { get; set; } = "";
        public int FileCount { get; set; }
        public bool SchedulerEnabled { get; set; }
        public int IntervalHours { get; set; }
        public int RetentionDays { get; set; }
        public DateTime? LastBackupTime { get; set; }
        public string Message { get; set; } = "";
    }

    /// <summary>
    /// 恢复请求（需二次确认）
    /// </summary>
    public class RestoreBackupRequest
    {
        public string FileName { get; set; } = "";
        /// <summary>
        /// 必须输入 RESTORE 才能执行，防止误操作
        /// </summary>
        public string ConfirmText { get; set; } = "";
    }

    /// <summary>
    /// 备份操作结果
    /// </summary>
    public class BackupOperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public string? FileName { get; set; }
    }
}
