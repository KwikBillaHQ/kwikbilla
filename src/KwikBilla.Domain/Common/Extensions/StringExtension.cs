namespace KwikBilla.Domain.Common.Extensions
{
    public static class StringExtension
    {
        public static string CapitalizeEachWord(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < words.Length; i++)
            {
                var word = words[i];

                words[i] = char.ToUpper(word[0]) +
                           (word.Length > 1 ? word.Substring(1).ToLower() : "");
            }

            return string.Join(" ", words);
        }

        public static string FirstWord(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words[0];
        }
    }
}