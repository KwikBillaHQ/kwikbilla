using KwikBilla.Application.Abstractions;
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
        UserManager<ApplicationUser> userManager) : IIdentityService
    {
        /// <summary>
        /// This method registers new merchants
        /// </summary>
        /// <param name="phone"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<Guid> RegisterAsync(string phone, CancellationToken ct)
        {
            var existing = await db.Merchants
                .FirstOrDefaultAsync(m => m.WhatsAppNumber == phone, ct);

            if (existing is not null) return existing.Id;

            await using var tx = await db.Database.BeginTransactionAsync(ct);

            var user = ApplicationUser.Create(phone);

            Check(await userManager.CreateAsync(user));
            Check(await userManager.AddToRoleAsync(user, SystemRole.Merchant.GetDescription()));

            var publicId = await GeneratePublicId(ct);
            var merchant = Merchant.Create(user.Id, phone, publicId);
            db.Merchants.Add(merchant);
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            return merchant.Id;
        }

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

        public async Task<bool> UserExistsAsync(string email)
        {
            return await userManager.FindByEmailAsync(email) != null;  
        }

        private static void Check(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new DomainException(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        async Task<string> GeneratePublicId(CancellationToken ct)
        {
            string publicId;
            do
            {
                publicId = MerchantPublicId.New();
            }
            while (await db.Set<Merchant>().AnyAsync(m => m.PublicId == publicId, ct));

            return publicId;
        }
    }
}