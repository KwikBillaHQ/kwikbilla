using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;
using Microsoft.AspNetCore.Identity;

namespace KwikBilla.Infrastructure
{
    public class Seeder
    {
        private static readonly SystemRole[] Roles = Enum.GetValues<SystemRole>();

        public static async Task SeedAsync(
            RoleManager<IdentityRole<Guid>> roleManager,
            IIdentityService identityService,
            AppSettings settings)
        {
            await SeedRoles(roleManager);
            await SeedAdmin(identityService, settings.Admin);
        }

        static async Task SeedRoles(RoleManager<IdentityRole<Guid>> roleManager)
        {
            foreach (var role in Roles)
            {
                if (await roleManager.RoleExistsAsync(role.GetDescription()))
                {
                    continue;
                }

                var result = await roleManager.CreateAsync(
                    new IdentityRole<Guid>(role.ToString()));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create role '{role}'.");
                }
            }
        }

        static async Task SeedAdmin(IIdentityService identityService, AdminSetting settings)
        {
            var exists = await identityService.UserExistsAsync(settings.Email);
            if (exists)
            {
                return;
            }

            await identityService.RegisterAsync(
                settings.Email,
                settings.Phone,
                settings.Password,
                "Super",
                "User",
                SystemRole.SuperAdmin,
                false);
        }
    }
}