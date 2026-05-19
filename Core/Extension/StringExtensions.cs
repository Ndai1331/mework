using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Core.Extension
{
	public static class StringExtensions
	{
		public static string GenerateSlug(this string phrase)
        {
            // Remove all accents and make the string lower case.  
            string output = phrase.RemoveAccents().ToLower();

            // Remove all special characters from the string.  
            output = Regex.Replace(output, @"[^A-Za-z0-9\s-]", "");

            // Remove all additional spaces in favour of just one.  
            output = Regex.Replace(output, @"\s+", " ").Trim();

            // Replace all spaces with the hyphen.  
            output = Regex.Replace(output, @"\s", "-");

            // Return the slug.  
            return output;
        }

        public static string RemoveAccents(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            text = text.Normalize(NormalizationForm.FormD);
            char[] chars = text.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray();

            return new string(chars).Normalize(NormalizationForm.FormC);
        }

        public static string ToNormalChar(this string str, string rplStr = "")
        {
            if (string.IsNullOrEmpty(str))
                return str;

            string normalized = str.Normalize(NormalizationForm.FormD);
            StringBuilder result = new StringBuilder();

            foreach (char c in normalized)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                {
                    result.Append(c);
                }
            }

            string withoutDiacritics = result.ToString().Normalize(NormalizationForm.FormC);

            return Regex.Replace(withoutDiacritics, "[^a-zA-Z0-9_.]+", rplStr, RegexOptions.Compiled);
        }
    }
}
