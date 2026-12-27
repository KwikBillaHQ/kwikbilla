namespace KwikBilla.Application.Onboarding.GetOnboardingSession
{
    public record SavedDetails(
        string FirstName, 
        string LastName, 
        string BusinessName, 
        string Email, 
        string BankCode, 
        string AccountNumber, 
        string AccountName);
}