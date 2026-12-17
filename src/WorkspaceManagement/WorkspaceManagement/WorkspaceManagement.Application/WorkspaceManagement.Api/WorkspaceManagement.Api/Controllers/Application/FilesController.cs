using Microsoft.AspNetCore.Mvc;
using System.IO;
using WorkspaceManagement.Api.Tools;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Service.Implementations.Applicaton;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Api.Controllers.Application
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ApiBaseController
    {
        private string[] permittedExtensions = { ".txt", ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".bmp", ".jpg", ".png", ".jpeg", ".gif", ".mp3", ".mp4" };
        private const int MaxFilesPerRequest = 10;
        private readonly IFilesService _filesService;

        public FilesController(IFilesService filesService)
        {
            _filesService = filesService;
        }
        [NonAction]
        private bool ValidFileName(string fileName)
        {
            string fileExtention = Path.GetExtension(fileName).ToLower();//判断文件的格式是否正确
            return permittedExtensions.Contains(fileExtention);
        }

        [HttpPost(nameof(UpoldFile))]
        public async Task<IActionResult> UpoldFile([FromForm] IFormCollection formcollection)
        {
            var files = formcollection.Files;//formcollection.Count > 0 这样的判断为错误的
            if (files == null || files.Count < 1)
            {
                return Fail("未获取到文件");
            }
            if (files.Count > MaxFilesPerRequest)
            {
                return Fail($"单次最多上传 {MaxFilesPerRequest} 个文件");
            }
            foreach (var item in files)
            {
                if (!ValidFileName(item.FileName))
                {
                    return Fail("文件非法");
                }
                if (item.Length <= 0)
                {
                    return Fail("文件内容为空");
                }
                if (item.Length > UploadFileHelper.MaxFileSizeBytes)
                {
                    return Fail($"单个文件不得超过 {UploadFileHelper.MaxFileSizeBytes / 1024 / 1024} MB");
                }
            }
            List<FilesEntity> fileList = new List<FilesEntity>();
            foreach (var file in files)
            {
                string filePath = await UploadFileHelper.UploadFileAsync(file);
                FilesEntity e = new FilesEntity();
                e.Id = Guid.NewGuid().ToString("N");
                e.FileFormat = Path.GetExtension(file.FileName).ToLower();
                e.FileName = file.FileName;
                e.Size = file.Length;
                e.CreateTime = DateTime.Now;
                e.FilePath = filePath;
                fileList.Add(e);
            }
            var rst = await _filesService.AddFiles(fileList);
            if (rst)
            {
                return Success(fileList);
            }
            return Fail("文件上传失败");
        }


        [HttpPost(nameof(Delete))]
        public async Task<IActionResult> Delete([FromBody] string  id)
        {
            _filesService.Delete(new FilesEntity() { Id=id });
            return Success();
        }
    }
}
