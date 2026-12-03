using System;
using System.Configuration;
using System.Data.Entity;
using System.Threading;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using EMobileStore.Migrations;
using EMobileStore.Models;

namespace EMobileStore
{
    public class MvcApplication : System.Web.HttpApplication
    {
        private static readonly object SeedSync = new object();
        private static int seedCompleted;
        private static long nextSeedAttemptTicks;

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            if (IsAppSettingEnabled("RequireHttps"))
            {
                GlobalFilters.Filters.Add(new RequireHttpsAttribute());
            }

            if (IsAppSettingEnabled("AutoMigrateDatabase"))
            {
                // Development convenience. Production releases should set
                // AutoMigrateDatabase=false and run Update-Database explicitly.
                Database.SetInitializer(
                    new MigrateDatabaseToLatestVersion<ApplicationDbContext, EMobileStore.Migrations.Configuration>());
            }
            else
            {
                Database.SetInitializer<ApplicationDbContext>(null);
            }

            // A database outage must not prevent the application from starting.
            // Seeding is retried at most once per minute on subsequent requests.
            EnsureIdentitySeed();
        }

        protected void Application_BeginRequest()
        {
            if (Volatile.Read(ref seedCompleted) == 0)
            {
                EnsureIdentitySeed();
            }
        }

        protected void Application_Error()
        {
            var exception = Server.GetLastError();
            var httpException = exception as HttpException;
            if (httpException != null && httpException.GetHttpCode() >= 400 && httpException.GetHttpCode() < 500)
            {
                return;
            }

            AppDiagnostics.Error("Unhandled application error.", exception);
        }

        private static bool IsAppSettingEnabled(string key)
        {
            return string.Equals(
                ConfigurationManager.AppSettings[key],
                "true",
                StringComparison.OrdinalIgnoreCase);
        }

        private static void EnsureIdentitySeed()
        {
            if (Volatile.Read(ref seedCompleted) == 1
                || DateTime.UtcNow.Ticks < Interlocked.Read(ref nextSeedAttemptTicks))
            {
                return;
            }

            lock (SeedSync)
            {
                if (Volatile.Read(ref seedCompleted) == 1
                    || DateTime.UtcNow.Ticks < Interlocked.Read(ref nextSeedAttemptTicks))
                {
                    return;
                }

                try
                {
                    IdentitySeed.EnsureSeeded();
                    Volatile.Write(ref seedCompleted, 1);
                }
                catch (Exception ex)
                {
                    Interlocked.Exchange(
                        ref nextSeedAttemptTicks,
                        DateTime.UtcNow.AddMinutes(1).Ticks);
                    AppDiagnostics.Error(
                        "Identity/database seeding failed; the next attempt will be retried after one minute.",
                        ex);
                }
            }
        }
    }
}
