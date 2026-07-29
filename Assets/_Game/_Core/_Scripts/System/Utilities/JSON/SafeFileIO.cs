using System;
using System.IO;
using System.Threading.Tasks;
using HBCore;

namespace Utilities
{
    /// <summary>
    /// Ghi/đọc file save an toàn: ghi ra file tạm rồi swap atomic, giữ 1 bản .bak.
    /// Tránh hỏng save data nếu app bị OS kill giữa lúc ghi (thường gặp trên Android).
    /// </summary>
    public static class SafeFileIO
    {
        /// <summary>Ghi atomic: tạo file .tmp, giữ bản cũ thành .bak, rồi swap vào path đích.</summary>
        public static void WriteAllTextSafe(string path, string content)
        {
            string tempPath = path + ".tmp";
            string backupPath = path + ".bak";

            File.WriteAllText(tempPath, content);

            if (File.Exists(path))
            {
                File.Replace(tempPath, path, backupPath);
            }
            else
            {
                File.Move(tempPath, path);
            }
        }

        /// <summary>
        /// Đọc file path; nếu lỗi/parse fail, thử fallback đọc file .bak.
        /// parse: hàm parse nội dung text thành T, ném exception nếu không hợp lệ.
        /// </summary>
        public static async Task<T> ReadWithFallbackAsync<T>(string path, Func<string, T> parse)
        {
            string backupPath = path + ".bak";

            if (File.Exists(path))
            {
                try
                {
                    string json = await File.ReadAllTextAsync(path);
                    return parse(json);
                }
                catch (Exception e)
                {
                    HBLog.LogError("Primary save corrupted (" + path + "): " + e.Message);
                }
            }

            if (File.Exists(backupPath))
            {
                try
                {
                    string json = await File.ReadAllTextAsync(backupPath);
                    T result = parse(json);
                    HBLog.LogWarning("Recovered save data from backup: " + backupPath);
                    return result;
                }
                catch (Exception e)
                {
                    HBLog.LogError("Backup save also corrupted (" + backupPath + "): " + e.Message);
                }
            }

            throw new IOException("No valid save data found for " + path);
        }
    }
}
