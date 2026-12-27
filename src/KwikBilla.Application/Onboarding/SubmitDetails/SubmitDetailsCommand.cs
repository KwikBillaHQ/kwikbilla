using System.Text.Json.Serialization;

namespace KwikBilla.Application.Onboarding.SubmitDetails
{
    public record SubmitDetailsCommand(string FirstName, 
        string LastName, 
        string BusinessName, 
        string Email, 
        string BankCode, 
        string AccountNumber, 
        bool Agreed)
    {
        [JsonIgnore]
        public Guid SessionId { get; init; }
    }
}