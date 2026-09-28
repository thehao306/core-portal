using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace CenIT.CMS.Core.Helper
{
    public static class NormalizeFileNameHelper
    {
        public static string NormalizeFileName(string fileName)
        {
            // Lấy tên không có extension
            var name = Path.GetFileNameWithoutExtension(fileName);
            var extension = Path.GetExtension(fileName);

            // Bỏ dấu tiếng Việt
            string normalized = name.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            var noAccent = sb.ToString().Normalize(NormalizationForm.FormC);

            // Chuyển sang lowercase
            noAccent = noAccent.ToLower();

            // Thay ký tự đặc biệt & khoảng trắng → -
            noAccent = Regex.Replace(noAccent, @"[^a-z0-9]+", "-");
            noAccent = noAccent.Trim('-');

            // Thêm ngày giờ
            var timeStamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");

            return $"{noAccent}-{timeStamp}{extension}";
        }
    }
}
