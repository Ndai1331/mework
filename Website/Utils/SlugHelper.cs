using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Website.Utils
{
    public static class SlugHelper
    {
        /// <summary>
        /// Chuyển đổi chuỗi tiếng Việt có dấu sang slug (chữ thường, không dấu, ngăn cách bằng dấu gạch ngang)
        /// </summary>
        /// <param name="text">Chuỗi cần chuyển đổi</param>
        /// <returns>Slug đã được normalize</returns>
        public static string GenerateSlug(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Chuyển về chữ thường
            text = text.ToLowerInvariant().Trim();

            // Thay thế ký tự đặc biệt tiếng Việt: đ -> d, Đ -> d
            text = text.Replace("đ", "d").Replace("Đ", "d");

            // Loại bỏ dấu tiếng Việt
            text = RemoveDiacritics(text);

            // Thay thế khoảng trắng và ký tự đặc biệt bằng dấu gạch ngang
            text = Regex.Replace(text, @"[^a-z0-9\s-]", "");
            text = Regex.Replace(text, @"\s+", "-");
            text = Regex.Replace(text, @"-+", "-");

            // Loại bỏ dấu gạch ngang ở đầu và cuối
            text = text.Trim('-');

            return text;
        }

        /// <summary>
        /// Loại bỏ dấu tiếng Việt
        /// </summary>
        private static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>
        /// So sánh slug (case-insensitive, bỏ qua dấu gạch ngang thừa)
        /// </summary>
        public static bool CompareSlug(string? slug1, string? slug2)
        {
            if (string.IsNullOrWhiteSpace(slug1) || string.IsNullOrWhiteSpace(slug2))
                return false;

            var normalized1 = NormalizeSlug(slug1);
            var normalized2 = NormalizeSlug(slug2);

            return string.Equals(normalized1, normalized2, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Normalize slug (loại bỏ dấu gạch ngang thừa, chữ thường, xử lý underscore)
        /// </summary>
        public static string NormalizeSlug(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
                return string.Empty;

            slug = slug.ToLowerInvariant().Trim();
            // Thay thế underscore bằng dấu gạch ngang để chuẩn hóa
            slug = slug.Replace("_", "-");
            // Loại bỏ dấu gạch ngang thừa
            slug = Regex.Replace(slug, @"-+", "-");
            slug = slug.Trim('-');

            return slug;
        }
    }
}

