namespace KwikBilla.Domain.Common.Enums
{
    public enum IncomingMessageType : byte
    {
        Text = 1,
        Interactive,
        Document,
        Button,
        Audio
    }
}