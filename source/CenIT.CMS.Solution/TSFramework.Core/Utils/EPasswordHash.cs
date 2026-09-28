using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using TSFramework.Core.Utils.Crypto;

namespace TSFramework.Core.Utils
{
    public class UPasswordHash
    {
        // [ATTT SEC-PWD-06] Tiền tố đánh dấu hash PBKDF2 (thuật toán mới, an toàn).
        // Định dạng lưu trong cột Password:  PBKDF2$<salt>$<hash>
        //   - <salt> là chuỗi "{iterations}.{base64salt}" do Pbkdf2Crypto sinh ra.
        //   - <hash> là base64 của khoá dẫn xuất.
        // Hash SHA-1 cũ KHÔNG có tiền tố này (40 ký tự hex hoa) -> dùng để nhận biết.
        public const string Pbkdf2Prefix = "PBKDF2$";

        private static readonly Regex Sha1HexPattern = new Regex("^[0-9A-Fa-f]{40}$", RegexOptions.Compiled);

        #region API mới (khuyến nghị dùng)

        /// <summary>
        /// [ATTT] Tạo hash PBKDF2 tự chứa salt, dùng khi đặt/đổi mật khẩu mới.
        /// Trả về chuỗi dạng PBKDF2$&lt;salt&gt;$&lt;hash&gt; để lưu thẳng vào cột Password.
        /// </summary>
        public static string CreateHash(string password)
        {
            var crypto = new Pbkdf2Crypto();
            var hash = crypto.Compute(password);      // đồng thời sinh salt vào crypto.Salt
            return Pbkdf2Prefix + crypto.Salt + "$" + hash;
        }

        /// <summary>
        /// [ATTT] Kiểm tra một hash đã lưu có phải định dạng SHA-1 cũ (cần migrate) hay không.
        /// </summary>
        public static bool IsLegacyHash(string storedPassword)
        {
            if (string.IsNullOrEmpty(storedPassword)) return false;
            if (storedPassword.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal)) return false;
            return Sha1HexPattern.IsMatch(storedPassword);
        }

        /// <summary>
        /// [ATTT] Xác thực mật khẩu thô với hash đã lưu, hỗ trợ CẢ hai định dạng:
        ///   - PBKDF2 mới: storedPassword có tiền tố PBKDF2$ (bỏ qua tham số legacySalt).
        ///   - SHA-1 cũ:  storedPassword là 40 hex, salt lấy từ cột Salt (legacySalt).
        /// Dùng constant-time compare để chống timing attack.
        /// </summary>
        public static bool VerifyPassword(string password, string storedPassword, string legacySalt)
        {
            if (string.IsNullOrEmpty(storedPassword)) return false;

            // (1) PBKDF2 mới
            if (storedPassword.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal))
            {
                var body = storedPassword.Substring(Pbkdf2Prefix.Length);
                var sep = body.IndexOf('$');
                if (sep <= 0) return false;

                var salt = body.Substring(0, sep);
                var expected = body.Substring(sep + 1);

                var crypto = new Pbkdf2Crypto();
                var actual = crypto.Compute(password, salt); // dùng lại đúng salt+iterations
                return FixedTimeEquals(actual, expected);
            }

            // (2) SHA-1 cũ:  UPPER(hex(SHA1(password + salt)))
            var legacy = ComputeLegacySha1(password, legacySalt ?? string.Empty);
            return FixedTimeEquals(legacy, storedPassword.ToUpperInvariant());
        }

        /// <summary>
        /// Tính hash SHA-1 theo đúng công thức của SP cũ (để verify tài khoản chưa migrate).
        /// </summary>
        public static string ComputeLegacySha1(string password, string salt)
        {
            using (var algorithm = SHA1.Create())
            {
                var data = algorithm.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
                var sb = new StringBuilder(data.Length * 2);
                foreach (var b in data) sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        #endregion

        #region API cũ (giữ để không phá vỡ các chỗ đang gọi)

        public static string GenerateHashPassword(string password)
        {
            ICryptoService cryptoService = new Pbkdf2Crypto();
            return cryptoService.Compute(password);
        }

        public static string GenerateSalt(string password)
        {
            ICryptoService cryptoService = new Pbkdf2Crypto();
            return cryptoService.GenerateSalt(32);
        }

        // [ATTT SEC-PWD-06] TRƯỚC ĐÂY hàm này băm SHA-1 (không an toàn). Nay chuyển sang
        // PBKDF2 để mọi luồng đặt/đổi/reset mật khẩu tự động tạo hash mạnh mà KHÔNG phải
        // sửa từng controller. Tham số salt được giữ để tương thích chữ ký hàm nhưng
        // KHÔNG còn dùng (PBKDF2 tự sinh & tự chứa salt trong chuỗi trả về).
        public static string GenerateCryptoPassword(string password, string salt)
        {
            return CreateHash(password);
        }

        public static bool IsCompare(string cryptoPassword1, string cryptoPassword2)
        {
            ICryptoService cryptoService = new Pbkdf2Crypto();
            return cryptoService.Compare(cryptoPassword1, cryptoPassword2);
        }

        #endregion

        /// <summary>
        /// So sánh chuỗi theo thời gian hằng số (chống timing attack).
        /// </summary>
        private static bool FixedTimeEquals(string a, string b)
        {
            if (a == null || b == null) return false;
            if (a.Length != b.Length) return false;
            var diff = 0;
            for (var i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
