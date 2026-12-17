using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Dtos;

namespace WorkspaceManagement.IRepository.System
{
    public interface IBackupRepository
    {
        /// <summary>
        /// 当前配置的备份目录（绝对路径）
        /// </summary>
        string GetBackupDirectory();

        /// <summary>
        /// 当前数据库名
        /// </summary>
        string GetDatabaseName();

        /// <summary>
        /// 列出所有备份文件
        /// </summary>
        IEnumerable<BackupFileDto> ListBackups();

        /// <summary>
        /// 执行一次完整备份，返回文件名
        /// </summary>
        Task<BackupOperationResult> CreateBackupAsync(string kind);

        /// <summary>
        /// 删除备份文件
        /// </summary>
        BackupOperationResult DeleteBackup(string fileName);

        /// <summary>
        /// 获取备份文件绝对路径（用于下载，带文件名安全校验）
        /// </summary>
        string? GetBackupFilePath(string fileName);

        /// <summary>
        /// 从指定备份恢复数据库（危险操作）
        /// </summary>
        Task<BackupOperationResult> RestoreBackupAsync(string fileName);
    }
}
