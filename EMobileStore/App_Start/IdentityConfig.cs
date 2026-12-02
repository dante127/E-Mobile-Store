using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using EMobileStore.Models;

namespace EMobileStore
{
    public class EmailService : IIdentityMessageService
    {
        public async Task SendAsync(IdentityMessage message)
        {
            var host = Environment.GetEnvironmentVariable("EMOBILESTORE_SMTP_HOST")
                ?? ConfigurationManager.AppSettings["SmtpHost"];
            var from = Environment.GetEnvironmentVariable("EMOBILESTORE_SMTP_FROM")
                ?? ConfigurationManager.AppSettings["SmtpFrom"];
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
            {
                AppDiagnostics.Warning("SMTP is not configured; an email was not sent.");
                return;
            }

            var port = 25;
            int configuredPort;
            var portValue = Environment.GetEnvironmentVariable("EMOBILESTORE_SMTP_PORT")
                ?? ConfigurationManager.AppSettings["SmtpPort"];
            if (int.TryParse(portValue, out configuredPort))
            {
                port = configuredPort;
            }

            using (var client = new SmtpClient(host, port))
            {
                var enableSsl = Environment.GetEnvironmentVariable("EMOBILESTORE_SMTP_ENABLE_SSL")
                    ?? ConfigurationManager.AppSettings["SmtpEnableSsl"];
                client.EnableSsl = string.Equals(
                    enableSsl,
                    "true",
                    StringComparison.OrdinalIgnoreCase);

                var username = Environment.GetEnvironmentVariable("EMOBILESTORE_SMTP_USERNAME")
                    ?? ConfigurationManager.AppSettings["SmtpUsername"];
                if (!string.IsNullOrWhiteSpace(username))
                {
                    var password = Environment.GetEnvironmentVariable("EMOBILESTORE_SMTP_PASSWORD")
                        ?? ConfigurationManager.AppSettings["SmtpPassword"];
                    client.Credentials = new NetworkCredential(username, password);
                }

                using (var mail = new MailMessage(from, message.Destination, message.Subject, message.Body))
                {
                    mail.IsBodyHtml = true;
                    await client.SendMailAsync(mail);
                }
            }
        }
    }

    public class SmsService : IIdentityMessageService
    {
        public async Task SendAsync(IdentityMessage message)
        {
            var webhookUrl = Environment.GetEnvironmentVariable("EMOBILESTORE_SMS_WEBHOOK_URL")
                ?? ConfigurationManager.AppSettings["SmsWebhookUrl"];
            if (string.IsNullOrWhiteSpace(webhookUrl))
            {
                AppDiagnostics.Warning("SMS is not configured; a text message was not sent.");
                return;
            }

            using (var client = new HttpClient())
            {
                var payload = JsonConvert.SerializeObject(new
                {
                    to = message.Destination,
                    text = message.Body
                });

                using (var content = new StringContent(payload, Encoding.UTF8, "application/json"))
                {
                    var response = await client.PostAsync(webhookUrl, content);
                    response.EnsureSuccessStatusCode();
                }
            }
        }
    }

    // Configure the application user manager used in this application. UserManager is defined in ASP.NET Identity and is used by the application.
    public class ApplicationUserManager : UserManager<ApplicationUser>
    {
        public ApplicationUserManager(IUserStore<ApplicationUser> store)
            : base(store)
        {
        }

        public static ApplicationUserManager Create(IdentityFactoryOptions<ApplicationUserManager> options, IOwinContext context) 
        {
            var manager = new ApplicationUserManager(new UserStore<ApplicationUser>(context.Get<ApplicationDbContext>()));
            // Configure validation logic for usernames
            manager.UserValidator = new UserValidator<ApplicationUser>(manager)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = true
            };

            // Configure validation logic for passwords
            manager.PasswordValidator = new PasswordValidator
            {
                RequiredLength = 6,
                RequireNonLetterOrDigit = true,
                RequireDigit = true,
                RequireLowercase = true,
                RequireUppercase = true,
            };

            // Configure user lockout defaults
            manager.UserLockoutEnabledByDefault = true;
            manager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            manager.MaxFailedAccessAttemptsBeforeLockout = 5;

            // Register two factor authentication providers. This application uses Phone and Emails as a step of receiving a code for verifying the user
            // You can write your own provider and plug it in here.
            manager.RegisterTwoFactorProvider("Phone Code", new PhoneNumberTokenProvider<ApplicationUser>
            {
                MessageFormat = "Your security code is {0}"
            });
            manager.RegisterTwoFactorProvider("Email Code", new EmailTokenProvider<ApplicationUser>
            {
                Subject = "Security Code",
                BodyFormat = "Your security code is {0}"
            });
            manager.EmailService = new EmailService();
            manager.SmsService = new SmsService();
            var dataProtectionProvider = options.DataProtectionProvider;
            if (dataProtectionProvider != null)
            {
                manager.UserTokenProvider = 
                    new DataProtectorTokenProvider<ApplicationUser>(dataProtectionProvider.Create("ASP.NET Identity"));
            }
            return manager;
        }
    }

    // Configure the application sign-in manager which is used in this application.
    public class ApplicationSignInManager : SignInManager<ApplicationUser, string>
    {
        public ApplicationSignInManager(ApplicationUserManager userManager, IAuthenticationManager authenticationManager)
            : base(userManager, authenticationManager)
        {
        }

        public override Task<ClaimsIdentity> CreateUserIdentityAsync(ApplicationUser user)
        {
            return user.GenerateUserIdentityAsync((ApplicationUserManager)UserManager);
        }

        public static ApplicationSignInManager Create(IdentityFactoryOptions<ApplicationSignInManager> options, IOwinContext context)
        {
            return new ApplicationSignInManager(context.GetUserManager<ApplicationUserManager>(), context.Authentication);
        }
    }
}
