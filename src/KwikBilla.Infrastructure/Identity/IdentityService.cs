using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;
using KwikBilla.Domain.Entities;
using KwikBilla.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Infrastructure.Identity
{
    internal class IdentityService(KwikBillaDbContext db, 
        UserManager<ApplicationUser> userManager) : IIdentityService, IMerchantRegistration
    {
        /// <summary>
        /// This method registers non-merchant internal users
        /// </summary>
        /// <param name="email"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="password"></param>
        /// <param name="firstName"></param>
        /// <param name="lastName"></param>
        /// <param name="role"></param>
        /// <param name="forNew"></param>
        /// <returns></returns>
        public async Task RegisterAsync(
                    string email,
                    string phoneNumber,
                    string password,
                    string firstName,
                    string lastName,
                    SystemRole role,
                    bool forNew = true)
        {
            ApplicationUser user = null!;
            try
            {
                user = ApplicationUser.Create(email, phoneNumber, firstName, lastName, !forNew);
                Check(await userManager.CreateAsync(user, password));

                Check(await userManager.AddToRoleAsync(user, role.GetDescription()));
            }
            catch (Exception)
            {
                if (user != null)
                {
                    await userManager.DeleteAsync(user);
                }

                throw;
            }
        }

        /// <summary>
        /// Registers merchants
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="pin"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        /// <exception cref="ConflictException"></exception>
        public async Task<RegisteredMerchant> RegisterAsync(Guid sessionId, string pin, CancellationToken ct)
        {
            var session = await db.OnboardingSessions
            .FirstAsync(s => s.Id == sessionId, ct);

            if (session.CompletedAt is not null)
                throw new ConflictException("You're already set up");

            var conversation = await db.Conversations
                .FirstAsync(c => c.Id == session.ConversationId, ct);

            var phone = conversation.PhoneNumber;

            if (await userManager.FindByEmailAsync(session.Email!) is not null)
                throw new ConflictException("That email is already in use");

            await using var tx = await db.Database.BeginTransactionAsync(ct);

            var user = ApplicationUser.Create(phone, session.Email!, session.FirstName!, session.LastName!);
           
            Check(await userManager.CreateAsync(user));
            Check(await userManager.AddToRoleAsync(user, SystemRole.Merchant.GetDescription()));

            string publicId;
            do publicId = PublicIdGenerator.Merchant();
            while (await db.Merchants.AnyAsync(m => m.PublicId == publicId, ct));

            var merchant = Merchant.Create(user.Id, phone, publicId);
            merchant.CompleteOnboarding(session.BusinessName!);
            db.Merchants.Add(merchant);

            db.PayoutAccounts.Add(PayoutAccount
                .Create(merchant.Id, 
                    session.AccountNumber!, 
                    session.AccountName!, 
                    session.BankCode!, 
                    null));

            db.MerchantSecurities.Add(MerchantSecurity
                .Create(merchant.Id, new PasswordHasher<ApplicationUser>().HashPassword(user, pin)));

            var tokens = await db.AccessTokens
                .Where(t => t.ReferenceId == sessionId && 
                    t.Type == AccessTokenType.Onboarding && 
                    t.UsedAt == null)
                .ToListAsync(ct);

            tokens.ForEach(t => t.MarkUsed());

            session.Complete();
            conversation.End();

            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new(merchant.Id, publicId, phone);
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            return await userManager.FindByEmailAsync(email) != null;  
        }

        public async Task<string> GetUserName(string userName)
        {
            var user = await userManager.FindByNameAsync(userName);

            return user != null ? 
                string.Format("{0} {1}", user.FirstName, user.LastName) : 
                string.Empty;
        }

        private static void Check(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new DomainException(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}