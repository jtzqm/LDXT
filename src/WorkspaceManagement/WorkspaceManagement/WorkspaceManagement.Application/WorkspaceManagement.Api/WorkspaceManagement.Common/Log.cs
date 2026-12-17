namespace WorkspaceManagement.Common
{
    /// <summary>
    /// 轻量文件日志：
    ///  - 写入加锁，避免并发请求同时写同一文件时因文件占用抛 IOException；
    ///  - 按天分文件，单文件超过 MaxFileSizeBytes 自动滚动（追加 _1/_2 后缀）；
    ///  - 自动清理超过 RetentionDays 天的旧日志；
    ///  - 任何写日志失败都被吞掉，日志问题绝不拖垮业务请求。
    /// </summary>
    public static class Log
    {
        private static readonly object SyncRoot = new object();
        private const long MaxFileSizeBytes = 10L * 1024 * 1024; // 10MB
        private const int RetentionDays = 30;

        private static string LogDirectory =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");

        public static void WriteMsg(string msg)
        {
            try
            {
                WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {msg}");
            }
            catch
            {
                // 日志失败不影响主流程
            }
        }

        public static void WriteMsg(Exception ex)
        {
            if (ex == null) return;
            try
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine("**************************************");
                sb.AppendLine("Message:" + ex.Message);
                sb.AppendLine("StackTrace:" + ex.StackTrace);

                var innerException = ex.InnerException;
                while (innerException != null)
                {
                    sb.AppendLine("============================================");
                    sb.AppendLine("InnerException Message:" + innerException.Message);
                    sb.AppendLine("InnerException StackTrace:" + innerException.StackTrace);
                    sb.AppendLine("============================================");
                    innerException = innerException.InnerException;
                }

                sb.AppendLine("**************************************");
                WriteLine(sb.ToString());
            }
            catch
            {
                // 日志失败不影响主流程
            }
        }

        private static void WriteLine(string content)
        {
            lock (SyncRoot)
            {
                string dir = LogDirectory;
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string datePart = DateTime.Now.ToString("yyyy-MM-dd");
                string path = Path.Combine(dir, datePart + ".txt");

                // 单文件过大时滚动到 date_1.txt / date_2.txt ...
                if (File.Exists(path) && new FileInfo(path).Length >= MaxFileSizeBytes)
                {
                    int index = 1;
                    string rolled;
                    do
                    {
                        rolled = Path.Combine(dir, $"{datePart}_{index}.txt");
                        index++;
                    } while (File.Exists(rolled) && new FileInfo(rolled).Length >= MaxFileSizeBytes);
                    path = rolled;
                }

                File.AppendAllText(path, content + Environment.NewLine);
                CleanupOldLogs(dir);
            }
        }

        private static void CleanupOldLogs(string dir)
        {
            try
            {
                var cutoff = DateTime.Now.AddDays(-RetentionDays);
                foreach (var file in Directory.GetFiles(dir, "*.txt"))
                {
                    var info = new FileInfo(file);
                    if (info.LastWriteTime < cutoff)
                    {
                        info.Delete();
                    }
                }
            }
            catch
            {
                // 清理失败忽略
            }
        }
    }
}
