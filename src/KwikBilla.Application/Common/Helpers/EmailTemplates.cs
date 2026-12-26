using KwikBilla.Application.Common.Models.Email;
using System.Net;

namespace KwikBilla.Application.Common.Helpers
{
    public class EmailTemplates
    {
        public const string Layout = "layout";

        public static EmailContent VerificationCode(string firstName, string code, int expires) => new(
            "Your KwikBilla Verification Code",
            $"""
            <p style='font-size: 16px; margin-bottom: 8px; color: #444;'>Hi {WebUtility.HtmlEncode(firstName)},</p>
            <p style='font-size: 16px; margin-bottom: 8px; color: #444;'>
                Thank you for signing up. To complete your account verification, please use the verification code below:
            </p>
            <div style='text-align: center; padding: 30px; background: #f3f7fc; border-radius: 10px; margin: 30px 0;'>
                <div style='color: #ff8a00; font-size: 12px; text-transform: uppercase; letter-spacing: 1px; margin-bottom: 10px; opacity: 0.9'>Verification Code</div>
                <div style='font-size: 28px; font-weight: 700; color: #0f3b63; letter-spacing: 8px; font-family: "Courier New", monospace; margin: 0; word-break: break-all;'>{WebUtility.HtmlEncode(code)}</div>
            </div>
            <p style='font-size: 16px; margin-bottom: 8px; color: #444;'>
                This code will expire in <strong>{expires} minutes</strong>.
            </p>
            """); 
    }
}