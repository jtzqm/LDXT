using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WorkspaceManagement.Api.WorkspaceFilter;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Api.Controllers.System
{
    [ApiController]
    [Route("api/[controller]")]
    public class BackupController : ApiBaseController
    {
        private readonly IBackupService _backupService;

        public BackupController(IBackupService backupService)
        {
            _backupService = backupService;
        }

        [HttpGet(nameof(GetStatus))]
        public IActionResult GetStatus()
        {
            var result = _backupService.GetStatus();
            if (!string.IsNullOrEmpty(result.DatabaseName) && result.DatabaseName.Contains("multCompany"))
            {
                result.Message = result.Message + "（当前为本地数据库）";
            }
            return Success(result);
        }

        [HttpGet(nameof(GetList))]
        public IActionResult GetList()
        {
            return Success(_backupService.ListBackups());
        }

        [HttpPost(nameof(Create))]
        public async Task<IActionResult> Create()
        {
            if (!IsAdmin())
            {
                return Fail("仅系统管理员可执行备份操作");
            }
            var result = await _backupService.CreateBackupAsync();
            return result.Success ? Success(result) : Fail(result.Message);
        }

        [HttpPost(nameof(Delete))]
        public IActionResult Delete([FromBody] DeleteBackupRequest request)
        {
            if (!IsAdmin())
            {
                return Fail("仅系统管理员可执行删除操作");
            }
            if (request == null || string.IsNullOrWhiteSpace(request.FileName))
            {
                return Fail("请指定备份文件名");
            }
            var result = _backupService.DeleteBackup(request.FileName);
            return result.Success ? Success(result) : Fail(result.Message);
        }

        [HttpGet($"{nameof(Download)}/{{fileName}}")]
        public IActionResult Download(string fileName)
        {
            if (!IsAdmin())
            {
                return Fail("仅系统管理员可下载备份");
            }
            var path = _backupService.GetBackupFilePath(fileName);
            if (path == null || !global::System.IO.File.Exists(path))
            {
                return Fail("备份文件不存在");
            }
            var stream = new global::System.IO.FileStream(path, global::System.IO.FileMode.Open, global::System.IO.FileAccess.Read, global::System.IO.FileShare.Read);
            return File(stream, "application/octet-stream", fileName);
        }

        [HttpPost(nameof(Restore))]
        public async Task<IActionResult> Restore([FromBody] RestoreBackupRequest request)
        {
            if (!IsAdmin())
            {
                return Fail("仅系统管理员可执行恢复操作");
            }
            var result = await _backupService.RestoreBackupAsync(request);
            // 恢复成功后，当前连接会失效，前端需重新登录
            return result.Success ? Success(result) : Fail(result.Message);
        }

        /// <summary>
        /// 通过 funcs claim 判断是否具备系统管理权限（菜单 1904 = 查看全部数据）
        /// </summary>
        private bool IsAdmin()
        {
            var funcsClaim = User.Claims.FirstOrDefault(item => item.Type == "funcs")?.Value;
            if (string.IsNullOrEmpty(funcsClaim))
            {
                return false;
            }
            return funcsClaim.Split(',').Any(f => f == "1904" || f == "1");
        }
    }

    public class DeleteBackupRequest
    {
        public string FileName { get; set; } = "";
    }
}
