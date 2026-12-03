# E-Mobile Store

An ASP.NET MVC 5 / Entity Framework 6 storefront for phones and accessories.
The application uses ASP.NET Identity for authentication and role-based
administration. The legacy `Customers` routes redirect to the Identity
login/registration pages.

## Prerequisites

- Windows with Visual Studio 2019 or later and the **ASP.NET and web
  development** workload
- .NET Framework 4.8 Developer Pack
- SQL Server LocalDB (included with Visual Studio) or another SQL Server
  instance
- NuGet package restore

The project is a .NET Framework web application; it cannot be built with the
`dotnet` CLI or on Linux/macOS.

## Getting started

1. Clone the repository and open `EMobileStore.sln`.
2. Restore NuGet packages and build the solution:

   ```bat
   nuget restore EMobileStore.sln
   msbuild EMobileStore.sln /m /p:Configuration=Debug /p:Platform="Any CPU"
   ```

   Visual Studio can do both steps automatically.

3. The development connection string uses LocalDB and creates `MobileStoreDb`:

   ```text
   Server=(localdb)\MSSQLLocalDB;Database=MobileStoreDb;Integrated Security=true;MultipleActiveResultSets=true
   ```

   Change `DefaultConnection` in `EMobileStore/Web.config`, or set the
   `EMOBILESTORE_CONNECTION_STRING` environment variable to a full connection
   string. The environment variable takes precedence and avoids committing
   credentials. The old `App_Data` MDF file is not attached or used.

4. Run the application with IIS Express. In development
   `AutoMigrateDatabase=true`, so the first database access creates/updates the
   schema and seeds:
   - the `Admin` role;
   - the four storefront categories;
   - a small starter catalog, but only when the `Products` table is empty.

5. To create an administrator, set these environment variables **before**
   starting the app:

   ```text
   EMOBILESTORE_ADMIN_EMAIL=admin@example.com
   EMOBILESTORE_ADMIN_PASSWORD=<a strong unique password>
   ```

   `AdminEmail` and `AdminPassword` app settings are also supported, but
   environment variables are preferred. If only the email is supplied and the
   Identity user already exists, that user is promoted to `Admin`.

6. Sign in at `/Account/Login`. The admin catalog UI is at `/Products`.

If the database is unavailable during startup, the failure is logged and the
application keeps running. Seeding is retried at most once per minute while the
site receives requests.

## Database migrations

The EF model uses automatic migrations (`Migrations/Configuration.cs`) rather
than a hand-authored initial baseline. Before changing a non-empty database,
follow [`docs/database-upgrade-rehearsal.md`](docs/database-upgrade-rehearsal.md)
against an isolated restore; this repository does not include a customer DB
on which a live rehearsal can be performed.

- **Development:** `AutoMigrateDatabase=true` uses
  `MigrateDatabaseToLatestVersion`. A new database is created and seeded on
  first use.
- **Existing/legacy database:** back it up and test the upgrade on a copy
  first. Automatic migrations cannot infer the intent of arbitrary legacy
  schema changes. The money-column update converts `Products.price` and
  `Orders.Payment` from SQL `float` to `decimal(18,2)`; existing values are
  rounded to cents during conversion. Review the data and generated SQL before
  production deployment. Review the generated SQL where possible:

  ```powershell
  Update-Database -Script
  ```

- **Production:** publish with the Release configuration (or set
  `AutoMigrateDatabase=false`) and apply migrations deliberately from the
  Package Manager Console:

  ```powershell
  Update-Database
  ```

  Run this against the production connection string during a maintenance
  window. Do not let a production web start perform an unreviewed schema
  upgrade.

`Configuration.Seed` adds categories by name and adds starter products only
when the product table is empty. It is safe to edit or delete the starter
products; they will not be recreated while any product exists.

## Configuration

### Application settings and environment variables

| Setting | Purpose |
| --- | --- |
| `DefaultConnection` / `EMOBILESTORE_CONNECTION_STRING` | SQL Server connection |
| `AutoMigrateDatabase` | Enables automatic migration at runtime; keep `false` in production |
| `RequireHttps` | Enables `RequireHttpsAttribute` and secure authentication cookies |
| `AdminEmail`, `AdminPassword` | Optional bootstrap admin (environment variables are preferred) |
| `PublicBaseUrl` / `EMOBILESTORE_PUBLIC_BASE_URL` | Canonical public origin for account confirmation and password-reset links; set to the HTTPS site origin (for example, `https://store.example.com`) |
| `SmtpHost`, `SmtpPort`, `SmtpFrom`, `SmtpUsername`, `SmtpPassword`, `SmtpEnableSsl` | Email delivery |
| `SmsWebhookUrl` | SMS delivery endpoint; the app POSTs JSON `{ "to": "...", "text": "..." }` |

Set `PublicBaseUrl` or `EMOBILESTORE_PUBLIC_BASE_URL` to the canonical HTTPS
origin used in account confirmation and password-reset emails. This must be a
trusted site origin (for example, `https://store.example.com`); the application
will not construct email links from the incoming request host. For local
HTTP development, `http://localhost` is permitted. Email-link generation fails
closed when this setting is missing or invalid.

The SMTP settings can also be supplied as `EMOBILESTORE_SMTP_HOST`,
`EMOBILESTORE_SMTP_PORT`, `EMOBILESTORE_SMTP_FROM`,
`EMOBILESTORE_SMTP_USERNAME`, `EMOBILESTORE_SMTP_PASSWORD`, and
`EMOBILESTORE_SMTP_ENABLE_SSL`. The SMS endpoint can be supplied as
`EMOBILESTORE_SMS_WEBHOOK_URL`. Environment variables take precedence.

If email/SMS settings are empty, delivery is skipped and a warning is written
to diagnostics. Password-reset and confirmation links require a working email
provider.

### Publishing

`Web.Release.config` is a transform applied by Visual Studio/Web Deploy
publishing. It:

- replaces `DefaultConnection` with a `CONFIGURE_SQL_SERVER` placeholder;
- disables `AutoMigrateDatabase`;
- enables `RequireHttps` and secure cookies;
- adds an HSTS header;
- removes the `debug` compilation attribute.

Before publishing, replace the connection-string placeholder or configure the
host's connection-string/secret store. Only enable `RequireHttps` when the
site has a valid HTTPS endpoint. If TLS terminates at a reverse proxy, ensure
the original scheme is forwarded correctly before enabling it.

The base `Web.config` keeps `debug="false"` so a non-transformed deployment
does not accidentally enable debug mode. `Web.Debug.config` re-enables it for
Debug publishing.

### Diagnostics

Errors and skipped email/SMS delivery are written to the configured trace
listeners and, on a best-effort basis, to:

```text
EMobileStore/App_Data/logs/emobile-store.log
```

The file rotates at approximately 1 MB and keeps one previous file. `App_Data`
and log files are excluded from Git. In production, also collect application
and web-server logs through the hosting platform; file logging is intentionally
small and is not a substitute for centralized monitoring.

## Running tests

`EMobileStore.Tests` contains NUnit tests. Run them from Visual Studio Test
Explorer, or from a Developer Command Prompt after building:

```bat
packages\NUnit.ConsoleRunner.3.12.0\tools\nunit3-console.exe EMobileStore.Tests\bin\Debug\EMobileStore.Tests.dll
```

CI is defined in `.github/workflows/ci.yml`. It verifies .NET Framework 4.8,
restores NuGet packages, builds the solution, and runs the tests on every push
and pull request.

## Dependency audit

The following runtime/client dependencies were updated. Versions were checked
against the GitHub Advisory Database for the NuGet ecosystem at the time of
the update.

| Component | Previous | Current | Notes |
| --- | --- | --- | --- |
| .NET Framework | 4.5.2 | 4.8 | Supported runtime and current Windows images |
| ASP.NET MVC | 5.2.3 | 5.2.9 | Current MVC 5 servicing release |
| ASP.NET Web API | 5.2.3 | 5.2.9 | Current Web API 5 servicing release |
| ASP.NET Web Pages / Razor | 3.2.3 | 3.2.9 | Matches MVC 5.2.9 |
| Entity Framework | 6.1.3 | 6.5.1 | Current EF 6 servicing release |
| ASP.NET Identity | 2.2.1 | 2.2.4 | Addresses CVE-2023-33170 |
| OWIN / Katana | 3.0.1 | 4.2.2 | Addresses CVE-2020-1045 and CVE-2022-29117 |
| Json.NET | 6.0.4 | 13.0.3 | Addresses CVE-2024-21907 |
| jQuery | 1.10.2 / 1.11.1 | 3.7.1 | Removes several known XSS issues |
| jQuery Validation | 1.11.1 | 1.19.5 | Addresses CVE-2021-21252 |
| Bootstrap | 3.0.0 / 3.3.7 | 3.4.1 | Includes the 3.x XSS fixes |
| Modernizr | 2.6.2 | 2.8.3 | Current 2.x release |
| Respond | 1.2.0 | 1.4.2 | Current release |
| DotNetCompilerPlatform | 1.0.0 | 3.6.0 | Current Roslyn CodeDom provider; the obsolete `Microsoft.Net.Compilers` package was removed |

`jQuery Migrate 3.4.1` is loaded as a temporary compatibility shim for older
storefront plugins. Remove it after those plugins are upgraded and their
browser-console warnings are resolved.

`WebGrease 1.5.2`, `Antlr 3.4.1.9004`, and
`Microsoft.AspNet.Web.Optimization 1.1.3` remain because they are build-time
packages with no matching advisories in the audit. The template-provided
browser plugins under `Content/js` (jQuery UI, Isotope, Owl Carousel,
RateYo, and others) are vendored separately and should be reviewed when the
template is next refreshed.

## Project layout

- `EMobileStore/Controllers` - MVC controllers (storefront, account, admin)
- `EMobileStore/Models` - EF entities and view models
- `EMobileStore/Views` - Razor views
- `EMobileStore/App_Start` - Identity, routing, bundling, diagnostics, and
  startup seeding
- `EMobileStore/Migrations` - EF migrations configuration and seed data
- `EMobileStore.Tests` - NUnit tests
- `.github/workflows` - CI build and test pipeline

## Security and operational notes

- Product administration (`/Products`) requires the `Admin` role. Category
  navigation and category filtering are read from the `Categories` table; the
  low/high price boundary is set by `Catalog.LowPriceMaximum` in `Web.config`.
- Cart, checkout, and rating endpoints require authentication and anti-forgery
  tokens.
- Checkout re-reads prices from the database and never collects raw card
  details. Checkout captures a shipping name/address and groups line records under
  one order reference, but it does not charge a payment method or arrange
  shipment. There is no payment gateway integration.
- Security headers include `X-Content-Type-Options`, `X-Frame-Options`, and
  `Referrer-Policy`; release publishing also enables HSTS.
- Legacy `Customer.Password` values are plaintext: they are never accepted for
  authentication and are cleared for all customers by the EF migration seed.
  Returning legacy customers must create an ASP.NET Identity account with a new
  password and confirm control of the matching email before password login is
  allowed; only then are non-empty legacy name/phone fields copied without
  overwriting current Identity profile
  values. SMTP must be configured for confirmation mail delivery. Legacy orders
  and customer rows are retained, but old credentials are not recoverable.
- Checkout validates and decrements available stock transactionally, captures
  shipping details, and uses decimal money columns. It is still a demonstration
  flow: orders are not paid or fulfilled until a payment provider and shipment
  process are selected and integrated.
