namespace KwikBilla.Domain.Common.Extensions
{
    public static class ByteExtension
    {
        public static string DetectContentType(this byte[] bytes)
        {
            if (bytes is null || bytes.Length < 4) return "application/octet-stream";

            // ── Audio ──
            if (At(bytes, 0, "OggS")) return "audio/ogg";
            if (At(bytes, 0, "fLaC")) return "audio/flac";
            if (At(bytes, 0, "#!AMR")) return "audio/amr";
            if (At(bytes, 0, "ID3")) return "audio/mpeg";
            if (bytes[0] == 0xFF && (bytes[1] & 0xE0) == 0xE0)
            {
                if ((bytes[1] & 0xF6) == 0xF0) return "audio/aac";
                if ((bytes[1] & 0x06) != 0) return "audio/mpeg";
            }

            if (At(bytes, 0, "RIFF") && bytes.Length >= 12)
            {
                if (At(bytes, 8, "WAVE")) return "audio/wav";
                if (At(bytes, 8, "WEBP")) return "image/webp";
            }

            // ── Images ──
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF) return "image/jpeg";
            if (At(bytes, 0, new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })) return "image/png";
            if (At(bytes, 0, "GIF8")) return "image/gif";

            // ── Documents ──
            if (At(bytes, 0, "%PDF")) return "application/pdf";
            if (At(bytes, 0, new byte[] { 0x50, 0x4B, 0x03, 0x04 })) return "application/zip";

            if (bytes.Length >= 12 && At(bytes, 4, "ftyp"))
            {
                if (At(bytes, 8, "M4A ") || At(bytes, 8, "M4B ")) return "audio/mp4";
                if (At(bytes, 8, "qt  ")) return "video/quicktime";
                if (At(bytes, 8, "3gp")) return "video/3gpp";
                if (At(bytes, 8, "heic") || At(bytes, 8, "heix") || At(bytes, 8, "mif1")) return "image/heic";
                if (At(bytes, 8, "avif")) return "image/avif";
                return "video/mp4";
            }

            return "application/octet-stream";
        }

        public static bool IsAudio(string contentType) =>
            contentType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase);

        public static string ExtensionFor(string contentType) =>
            contentType.Split(';')[0].Trim().ToLowerInvariant() switch
            {
                "audio/ogg" or "audio/opus" => ".ogg",
                "audio/mpeg" => ".mp3",
                "audio/wav" or "audio/x-wav" => ".wav",
                "audio/mp4" or "audio/x-m4a" => ".m4a",
                "audio/aac" => ".aac",
                "audio/amr" => ".amr",
                "audio/flac" => ".flac",
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/webp" => ".webp",
                "image/gif" => ".gif",
                "application/pdf" => ".pdf",
                "video/mp4" => ".mp4",
                _ => ".bin"
            };

        static bool At(byte[] b, int offset, string ascii)
        {
            if (b.Length < offset + ascii.Length) return false;
            for (int i = 0; i < ascii.Length; i++)
                if (b[offset + i] != (byte)ascii[i]) return false;
            return true;
        }

        static bool At(byte[] b, int offset, byte[] signature)
        {
            if (b.Length < offset + signature.Length) return false;
            for (int i = 0; i < signature.Length; i++)
                if (b[offset + i] != signature[i]) return false;
            return true;
        }
    }
}