namespace KwikBilla.Application.Common.Response
{
    public static class ResponseMessages
    {
        public static string GetMenuGreeting(string? name)
        {
            const string str = "Good day {0}.\n What would you like to do?";
            return string.IsNullOrWhiteSpace(name) ?
                string.Format(str, "").TrimEnd() :
                string.Format(str, name);

        }
    }
}