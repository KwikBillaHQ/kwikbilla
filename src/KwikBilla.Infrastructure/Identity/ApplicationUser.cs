using Microsoft.AspNetCore.Identity;
using System.Numerics;

namespace KwikBilla.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string? FirstName { get; private set; }
        public string? LastName { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        private ApplicationUser() { }

        public static ApplicationUser Create(string phone) => new()
        {
            Id = Guid.NewGuid(),
            UserName = phone,
            PhoneNumber = phone,
            PhoneNumberConfirmed = true
        };

        public static ApplicationUser Create(string email, 
            string phoneNumber, 
            string firstName, 
            string lastName, 
            bool confirm)
        {
            return new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phoneNumber,
                EmailConfirmed = confirm
            };
        }

        public void ConfirmEmail()
        {
            EmailConfirmed = true;
        }
    }
}