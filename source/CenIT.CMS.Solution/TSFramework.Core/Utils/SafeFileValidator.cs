using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace TSFramework.Core.Utils
{
    /// <summary>
    /// [ATTT SEC-06] Trình xác thực tệp tin an toàn: Kiểm tra đuôi file nghiêm ngặt + Magic Bytes + Chống Path Traversal
    /// </summary>
    public static class SafeFileValidator
    {
        private static readonly HashSet<string> BlacklistedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".cshtml", ".aspx", ".ashx", ".asmx", ".asp", ".cer", ".asa",
            ".php", ".php3", ".php4", ".php5", ".phtml", ".phar",
            ".jsp", ".jspx", ".jsw", ".jsv",
            ".exe", ".dll", ".bat", ".cmd", ".ps1", ".vbs", ".msi",
            ".cgi", ".pl", ".py", ".sh", ".config", ".cs"
        };

        private static readonly Dictionary<string, List<byte[]>> MagicBytesMap = new Dictionary<string, List<byte[]>>(StringComparer.OrdinalIgnoreCase)
        {
            { ".jpg", new List<byte[]> { new byte[] { 0xFF, 0xD8, 0xFF } } },
            { ".jpeg", new List<byte[]> { new byte[] { 0xFF, 0xD8, 0xFF } } },
            { ".png", new List<byte[]> { new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } } },
            { ".gif", new List<byte[]> { new byte[] { 0x47, 0x49, 0x46, 0x38 } } },
            { ".pdf", new List<byte[]> { new byte[] { 0x25, 0x50, 0x44, 0x46 } } },
            { ".zip", new List<byte[]> { new byte[] { 0x50, 0x4B, 0x03, 0x04 } } },
            { ".docx", new List<byte[]> { new byte[] { 0x50, 0x4B, 0x03, 0x04 } } },
            { ".xlsx", new List<byte[]> { new byte[] { 0x50, 0x4B, 0x03, 0x04 } } },
            { ".pptx", new List<byte[]> { new byte[] { 0x50, 0x4B, 0x03, 0x04 } } }
        };

        /// <summary>
        /// Chuẩn hóa và làm sạch tên file chống Path Traversal (loại bỏ ../, ký tự đặc biệt)
        /// </summary>
        public static string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return string.Empty;

            // Chỉ lấy tên file, cắt bỏ toàn bộ đường dẫn thư mục
            string cleanName = Path.GetFileName(fileName.Trim());

            // Loại bỏ các ký tự không hợp lệ của hệ điều hành
            string invalidChars = Regex.Escape(new string(Path.GetInvalidFileNameChars()));
            cleanName = Regex.Replace(cleanName, "[" + invalidChars + "]", "_");

            // Chống double extension nguy hiểm (vd: shell.aspx.jpg -> shell_aspx.jpg)
            var parts = cleanName.Split('.');
            if (parts.Length > 2)
            {
                for (int i = 1; i < parts.Length - 1; i++)
                {
                    if (BlacklistedExtensions.Contains("." + parts[i]))
                    {
                        parts[i] = parts[i] + "_blocked";
                    }
                }
                cleanName = string.Join(".", parts);
            }

            return cleanName;
        }

        /// <summary>
        /// Kiểm tra phần mở rộng tệp tin có nằm trong danh sách cho phép (so khớp chính xác, không dùng Contains)
        /// </summary>
        public static bool IsAllowedExtension(string fileName, string allowedExtensions)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(allowedExtensions))
                return false;

            string ext = Path.GetExtension(fileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(ext)) return false;

            // Nếu nằm trong danh sách đen tuyệt đối -> Chặn ngay
            if (BlacklistedExtensions.Contains(ext)) return false;

            var allowedList = allowedExtensions.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                               .Select(e => e.Trim().ToLowerInvariant())
                                               .Select(e => e.StartsWith(".") ? e : "." + e);

            return allowedList.Any(e => string.Equals(e, ext, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Kiểm tra chữ ký Magic Bytes của luồng dữ liệu tệp tin
        /// </summary>
        public static bool VerifyMagicBytes(Stream stream, string fileName)
        {
            if (stream == null || !stream.CanRead) return false;

            string ext = Path.GetExtension(fileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !MagicBytesMap.ContainsKey(ext))
            {
                // Nếu định dạng không có trong từ điển magic bytes bắt buộc (vd: .txt, .css), cho qua kiểm tra header
                return true;
            }

            var expectedSignatures = MagicBytesMap[ext];
            long originalPos = stream.CanSeek ? stream.Position : 0;

            try
            {
                if (stream.CanSeek) stream.Seek(0, SeekOrigin.Begin);

                byte[] buffer = new byte[16];
                int read = stream.Read(buffer, 0, buffer.Length);
                if (read < 3) return false;

                foreach (var signature in expectedSignatures)
                {
                    if (signature.Length <= read)
                    {
                        bool match = true;
                        for (int i = 0; i < signature.Length; i++)
                        {
                            if (buffer[i] != signature[i])
                            {
                                match = false;
                                break;
                            }
                        }
                        if (match) return true;
                    }
                }
                return false;
            }
            finally
            {
                if (stream.CanSeek) stream.Seek(originalPos, SeekOrigin.Begin);
            }
        }
    }
}
