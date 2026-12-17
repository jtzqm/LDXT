using System.Collections.Generic;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Dtos;

namespace WorkspaceManagement.Service.Interfaces.System
{
    public interface IBackupService
    {
        BackupStatusDto GetStatus();
        IEnumerable<BackupFileDto> ListBackups();
        Task<BackupOperationResult> CreateBackupAsync();
        BackupOperationResult DeleteBackup(string fileName);
        string? GetBackupFilePath(string fileName);
        Task<BackupOperationResult> RestoreBackupAsync(RestoreBackupRequest request);
    }
}
