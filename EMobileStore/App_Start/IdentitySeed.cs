using System;
using System.Configuration;
using EMobileStore.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace EMobileStore
{
    public static class AppRoles
    {
        public const string Admin = "Admin";
    }

    /// <summary>
    /// Creates the Admin role and, when configured, a bootstrap administrator.
    /// Set EMOBILESTORE_ADMIN_EMAIL / EMOBILESTORE_ADMIN_PASSWORD environment
    /// variables (or AdminEmail / AdminPassword app settings) before starting
    /// the application. An existing Identity user is promoted when only the
    /// email is supplied.
    /// </summary>
    public static class IdentitySeed
    {
        public static void EnsureSeeded()
        {
            var adminEmail = Environment.GetEnvironmentVariable("EMOBILESTORE_ADMIN_EMAIL")
                ?? ConfigurationManager.AppSettings["AdminEmail"];
            var adminPassword = Environment.GetEnvironmentVariable("EMOBILESTORE_ADMIN_PASSWORD")
                ?? ConfigurationManager.AppSettings["AdminPassword"];

            using (var context = new ApplicationDbContext())
            {
                using (var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context)))
                {
                    if (!roleManager.RoleExists(AppRoles.Admin))
                    {
                        var roleResult = roleManager.Create(new IdentityRole(AppRoles.Admin));
                        if (!roleResult.Succeeded)
                        {
                            throw new InvalidOperationException(
                                "Could not create the Admin role: " + string.Join(" ", roleResult.Errors));
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(adminEmail))
                {
                    return;
                }

                using (var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context)))
                {
                    userManager.UserValidator = new UserValidator<ApplicationUser>(userManager)
                    {
                        AllowOnlyAlphanumericUserNames = false,
                        RequireUniqueEmail = true
                    };
                    userManager.PasswordValidator = new PasswordValidator
                    {
                        RequiredLength = 6,
                        RequireNonLetterOrDigit = true,
                        RequireDigit = true,
                        RequireLowercase = true,
                        RequireUppercase = true
                    };

                    var user = userManager.FindByName(adminEmail);
                    if (user == null)
                    {
                        if (string.IsNullOrWhiteSpace(adminPassword))
                        {
                            return;
                        }

                        user = new ApplicationUser
                        {
                            UserName = adminEmail,
                            Email = adminEmail,
                            EmailConfirmed = true
                        };

                        var createResult = userManager.Create(user, adminPassword);
                        if (!createResult.Succeeded)
                        {
                            throw new InvalidOperationException(
                                "Could not create the bootstrap admin user: " + string.Join(" ", createResult.Errors));
                        }
                    }

                    if (!userManager.IsInRole(user.Id, AppRoles.Admin))
                    {
                        var addRoleResult = userManager.AddToRole(user.Id, AppRoles.Admin);
                        if (!addRoleResult.Succeeded)
                        {
                            throw new InvalidOperationException(
                                "Could not assign the Admin role: " + string.Join(" ", addRoleResult.Errors));
                        }
                    }
                }
            }
        }
    }
}