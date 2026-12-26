using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Extensions;

namespace KwikBilla.Domain.Entities
{
    public class EmailAttachment : BaseEntity
    {
        public Guid EmailId { get; private set; }
        public string FileName { get; private set; } = null!;
        public byte[] Content { get; private set; } = null!;
        public string ContentType { get; private set; } = null!;

        public static EmailAttachment Create(Guid emailId, string filename, byte[] content) => new()
        {
            EmailId = emailId,
            FileName = filename,
            Content = content,
            ContentType = content.DetectContentType()
        };
    }
}