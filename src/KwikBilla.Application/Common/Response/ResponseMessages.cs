namespace KwikBilla.Application.Common.Response
{
    public static class ResponseMessages
    {
        public static string GetMenuGreeting(string? name)
        {
            const string str = "Good day{0}\n";
            return string.IsNullOrWhiteSpace(name) ?
                string.Format(str, "") :
                string.Format(str, name);

        }
    }
}