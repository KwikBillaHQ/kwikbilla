using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;

namespace KwikBilla.Application.Common.Helpers
{
    public class StringHelpers
    {
        public static string ToMenuName(MainMenuItems menu)
        {
            return menu.GetDescription()
                .Replace("_", " ")
                .CapitalizeEachWord();
        }

        static string CleanTextToUpper(string text)
        {
            return !string.IsNullOrWhiteSpace(text) ? text.Trim()
                .Replace(",", "")
                .Replace(" ", "")
                .Replace("'", "")
                .ToUpper() : string.Empty;
        }
    }
}