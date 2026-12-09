using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Motivation.IdentityServer.Domain.Base;

namespace Motivation.IdentityServer.Infrastructure.DatabaseInitialization
{
    /// <summary>
    /// Database Initializer
    /// </summary>
    public static class DatabaseInitializer
    {
        /// <summary>
        /// Seeds one default users to database for demo purposes only
        /// </summary>
        /// <param name="serviceProvider"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            using var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            context.Database.Migrate();

            var roles = AppData.Roles.ToArray();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            foreach (var role in roles)
            {
                if (!context.Roles.Any(r => r.Name == role))
                {
                    roleManager
                        .CreateAsync(new ApplicationRole { Name = role, NormalizedName = role.ToUpper() })
                        .GetAwaiter()
                        .GetResult();
                }
            }

            if (!context.Users.Any(u => u.UserName == "tech_user"))
            {
                var seedPassword = configuration["TECH_USER_PASSWORD_SECRET"];
                if (string.IsNullOrWhiteSpace(seedPassword))
                {
                    throw new InvalidOperationException(
                        "TECH_USER_PASSWORD_SECRET is not configured. " +
                        "Please set it in .env.production file or environment variables.");
                }

                EnsureSeedUser(
                    scope.ServiceProvider,
                    context,
                    roles,
                    userName: "tech_user",
                    email: "tech_user@yandex.com",
                    normalizedEmail: "TECH_USER@YANDEX.RU",
                    firstName: "Технический",
                    lastName: "Пользователь",
                    password: seedPassword);
            }

            if (!context.Users.Any(u => u.UserName == "Analitic"))
            {
                var analiticPassword = configuration["ANALITIC_USER_PASSWORD_SECRET"];
                if (!string.IsNullOrWhiteSpace(analiticPassword))
                {
                    EnsureSeedUser(
                        scope.ServiceProvider,
                        context,
                        roles,
                        userName: "Analitic",
                        email: "analitic@yandex.com",
                        normalizedEmail: "ANALITIC@YANDEX.COM",
                        firstName: "Аналитик",
                        lastName: "Пользователь",
                        password: analiticPassword);
                }
            }

            if (!context.Users.Any(u => u.UserName == "Manager"))
            {
                var managerPassword = configuration["MANAGER_USER_PASSWORD_SECRET"];
                if (!string.IsNullOrWhiteSpace(managerPassword))
                {
                    EnsureSeedUser(
                        scope.ServiceProvider,
                        context,
                        [AppData.ManagerRoleName],
                        userName: "Manager",
                        email: "manager@yandex.com",
                        normalizedEmail: "MANAGER@YANDEX.COM",
                        firstName: "Менеджер",
                        lastName: "Пользователь",
                        password: managerPassword);
                }
            }

            context.SaveChanges();
        }

        private static void EnsureSeedUser(
            IServiceProvider serviceProvider,
            ApplicationDbContext context,
            string[] roles,
            string userName,
            string email,
            string normalizedEmail,
            string firstName,
            string lastName,
            string password)
        {
            var user = new ApplicationUser
            {
                Email = email,
                NormalizedEmail = normalizedEmail,
                UserName = userName,
                FirstName = firstName,
                LastName = lastName,
                NormalizedUserName = userName.ToUpperInvariant(),
                PhoneNumber = "+79000000000",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString("D"),
                ApplicationUserProfile = new ApplicationUserProfile
                {
                    CreatedAt = DateTime.Now,
                    CreatedBy = "SEED",
                    Permissions = new List<AppPermission>
                    {
                        new()
                        {
                            CreatedAt = DateTime.Now,
                            CreatedBy = "SEED",
                            PolicyName = "Profiles:Roles:Get",
                            Description = "Access policy for view Roles in user Profiles"
                        }
                    }
                }
            };

            var passwordHasher = new PasswordHasher<ApplicationUser>();
            user.PasswordHash = passwordHasher.HashPassword(user, password);

            var userStore = serviceProvider.GetRequiredService<ApplicationUserStore>();
            var result = userStore.CreateAsync(user).GetAwaiter().GetResult();
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Cannot create account '{userName}'.");
            }

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            foreach (var role in roles)
            {
                var roleAdded = userManager.AddToRoleAsync(user, role).GetAwaiter().GetResult();
                if (roleAdded.Succeeded)
                {
                    context.SaveChanges();
                }
            }
        }
    }
}
