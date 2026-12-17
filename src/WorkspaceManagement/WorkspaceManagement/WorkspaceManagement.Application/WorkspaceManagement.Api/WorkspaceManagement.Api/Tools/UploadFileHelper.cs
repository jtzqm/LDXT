namespace WorkspaceManagement.Api.Tools
{
    public class UploadFileHelper
    {
        const int WRITE_FILE_SIZE = 1024 * 1024 * 5;

        /// <summary>
        /// 单个附件大小上限（20MB）。超出直接拒绝，避免大文件占满磁盘或成为攻击载荷。
        /// </summary>
        public const long MaxFileSizeBytes = 20L * 1024 * 1024;

        public static async Task<string> UploadFileAsync(IFormFile file)
        {
            try
            {
                if (file != null && file.Length > 0)
                {
                    if (file.Length > MaxFileSizeBytes)
                    {
                        throw new InvalidOperationException("文件超过大小限制");
                    }
                    string contentType = file.ContentType;
                    string fileOrginname = file.FileName; //原始的文件名称
                    string fileExtention = Path.GetExtension(fileOrginname);
                    string appdoMain = AppDomain.CurrentDomain.BaseDirectory;

                    string uploadFilePath = "uploadFiles";
                    uploadFilePath = Path.Combine(uploadFilePath, DateTime.Now.ToString("yyyy-MM"), DateTime.Now.Day.ToString());

                    string fileupName = Guid.NewGuid().ToString("d") + fileExtention;
                    var filePath = Path.Combine(uploadFilePath, fileupName);
                    string fullPath = Path.Combine(appdoMain, filePath);//上传后文件保存的完整路径
                    var dirPath = Path.Combine(appdoMain + uploadFilePath);
                    if (!Directory.Exists(dirPath))
                    {
                        Directory.CreateDirectory(dirPath);
                    }
                    if (!System.IO.File.Exists(fullPath))
                    {
                        using var Stream = System.IO.File.Create(fullPath);
                    }
                    using (FileStream fileStream = new FileStream(fullPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite, WRITE_FILE_SIZE))
                    {
                        await file.CopyToAsync(fileStream);
                        return filePath;
                    }
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="filePath">相对路径</param>
        /// <returns></returns>
        public static bool DeleteFile(string filePath, out string msg)
        {
            try
            {
                string cdipath = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = Path.Combine(cdipath, filePath);//上传后文件保存的完整路径
                if (System.IO.File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
                msg = "删除成功";
                return true;
            }
            catch (Exception ex)
            {
                msg = "删除失败" + ex.Message;
                return false;
            }
        }
    }
}
