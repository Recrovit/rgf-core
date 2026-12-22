# RecroGrid Framework Core

[![NuGet version](https://img.shields.io/nuget/v/Recrovit.RecroGridFramework.Core)](https://www.nuget.org/packages/Recrovit.RecroGridFramework.Core/)
[![RecroGrid on NuGet](https://img.shields.io/nuget/v/RecroGrid.svg?label=RecroGrid)](https://www.nuget.org/packages/RecroGrid/)

## Package selection for Blazor backend APIs

> **Blazor backend APIs without Recroby reference `Recrovit.RecroGridFramework.Core` directly.**
>
> The recommended backend package for new Blazor applications is **`Recrovit.RecroGridFramework.AI.Recroby`**. It includes Core as a dependency. In both cases, NuGet resolves `RecroGrid` as a transitive dependency.

| Backend configuration | Direct package reference | Initialization |
| --- | --- | --- |
| With Recroby (recommended) | [![RGF.AI.Recroby on NuGet](https://img.shields.io/nuget/v/Recrovit.RecroGridFramework.AI.Recroby.svg?label=RGF.AI.Recroby)](https://www.nuget.org/packages/Recrovit.RecroGridFramework.AI.Recroby/) | `builder.AddRGFWithRecroby()` |
| Without Recroby | [![RGF.Core on NuGet](https://img.shields.io/nuget/v/Recrovit.RecroGridFramework.Core.svg?label=RGF.Core)](https://www.nuget.org/packages/Recrovit.RecroGridFramework.Core/) | `builder.AddRGF()` |

The [Blazor Quick Start](https://recrogridframework.com/quickstart) covers the backend API and the [Blazor client](https://www.nuget.org/packages/Recrovit.RecroGridFramework.Client.Blazor.UI/).

## What Core provides

RecroGrid Framework (RGF) Core connects Blazor clients to application data through an ASP.NET Core Web API. It registers the shared RGF runtime and controllers without an AI runtime dependency.

- Grids and Forms use Entity metadata and Entity Framework Core models to display, filter and edit related records.
- RecroSec controls access to application data. RecroDict supplies localized labels and messages.
- The anonymous `GET /api/rgf/capabilities` endpoint reports whether Recroby is enabled and whether the Blazor filter editor can show the **Ignore case** checkbox. With Core alone, `recrobyEnabled` is `false`.

Existing MVC hosts can opt into local ASP.NET Identity with `builder.AddRGF(useLegacyAspNetIdentity: true)`. The option defaults to `false` and requires the standard application cookie and RecroSec views backed by the application's Identity store when enabled.

### Recroby integration

Recroby can identify the relevant Grid from a natural language request, offer to open it directly and help users manage filters. With the Recroby package, `AddRGFWithRecroby()` from `Recrovit.RecroGridFramework.AI.Recroby.Extensions` replaces `AddRGF()` and initializes Core as well.

## Quick Start for an ASP.NET Core Web API without Recroby

This example uses the Core package, the root namespace `RgfApplication`, a SQL Server LocalDB development database and JWT bearer authentication. The API project also references [Microsoft.AspNetCore.Authentication.JwtBearer](https://www.nuget.org/packages/Microsoft.AspNetCore.Authentication.JwtBearer/) for its target framework.

### Application context

The first build after adding Core copies the EF Core context template to `Areas/RGF/DbModel/BaseDbContext.cs` if the file is absent. The generated namespace uses the application's root namespace followed by `.Area.RGF.DbModel`.

The partial `BaseDbContext` class can include the application's own entities. Projects that [integrate an existing context](https://recrovit.github.io/recrogrid-framework-docs/en/latest/docs/configuration/data-access/entity-framework.html) can disable the copy with `<RGFBaseDbContext>false</RGFBaseDbContext>` in the project file.

### Database and authentication settings

The `appsettings.json` example selects the database connection and enables automatic initialization of the RGF schema and base data.

The host uses `JwtBearerOptions:Provider` to select the provider section. The `Duende` example expects access tokens of type `at+jwt`. The `Authority` and `Audience` values are placeholders for the trusted identity provider's URL and the API's registered audience.

```json
{
  "ConnectionStrings": {
    "SQLServer": "Server=(localdb)\\MSSQLLocalDB;Database=RgfApplication;Trusted_Connection=True"
  },
  "Recrovit": {
    "RecroGridFramework": {
      "DefaultConnectionName": "SQLServer",
      "AutoMigrateRGFDatabase": true
    }
  },
  "JwtBearerOptions": {
    "Provider": "Duende",
    "Duende": {
      "Authority": "https://identity.example.com",
      "Audience": "api://RgfApplication",
      "TokenValidationParameters": {
        "ValidTypes": [ "at+jwt" ]
      }
    }
  }
}
```

Automatic initialization is opt-in and requires schema-change permissions. The application manages its own EF Core migrations separately. RGF administrators with access to `/RGF/Admin` can also initialize the database manually. The [database settings guide](https://recrovit.github.io/recrogrid-framework-docs/en/latest/docs/configuration/data-access/database-settings.html) covers manual initialization, PostgreSQL and Oracle.

### API registration

In `Program.cs`, the host registers RGF before the application context pool. `AddControllersWithViews()` supplies the rendering services used by RGF. The example prevents configuration from enabling SingleUserMode.

```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Recrovit.RecroGridFramework.Extensions;
using RgfApplication.Area.RGF.DbModel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var provider = builder.Configuration.GetValue("JwtBearerOptions:Provider", "Duende");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        builder.Configuration.Bind($"JwtBearerOptions:{provider}", options);
    });
builder.Services.AddAuthorization();

builder.AddRGF(allowSingleUserModeFromConfiguration: false);
builder.AddBaseDbContext();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRGF<BaseDbContext, BaseDbContextPool, BaseDbContextPool>();

app.MapControllers();
app.Run();
```

The Blazor client requests script and stylesheet references and UI dictionaries without a bearer token. Applying `RequireAuthorization()` to all controllers blocks these requests. The host must protect endpoints that require sign-in, for example by applying [`[Authorize]`](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/simple) to individual controllers or actions. RecroSec checks permissions for RGF operations separately.

`UseRGF` registers framework routes and checks the RGF database version. Initialization errors appear in the application logs and may leave the host running.

For direct browser calls from a different origin, the API needs a [CORS policy](https://recrovit.github.io/recrogrid-framework-docs/en/latest/docs/configuration/api/direct-api-access.html) for the allowed client origins. The host calls `UseCors` between `UseRouting` and `UseAuthentication`.

## Blazor client packages

| Purpose | NuGet packages |
| --- | --- |
| Blazor UI and charts | [![RGF.Client.Blazor.UI on NuGet](https://img.shields.io/nuget/v/Recrovit.RecroGridFramework.Client.Blazor.UI.svg?label=RGF.Client.Blazor.UI)](https://www.nuget.org/packages/Recrovit.RecroGridFramework.Client.Blazor.UI/) [![RGF.Blazor.RgfApexCharts on NuGet](https://img.shields.io/nuget/v/Recrovit.RecroGridFramework.Blazor.RgfApexCharts.svg?label=RGF.Blazor.RgfApexCharts)](https://www.nuget.org/packages/Recrovit.RecroGridFramework.Blazor.RgfApexCharts/) |
| Authentication and API proxy | [![RGF.Client.Blazor.Host.OpenIdConnect on NuGet](https://img.shields.io/nuget/v/Recrovit.RecroGridFramework.Client.Blazor.Host.OpenIdConnect.svg?label=RGF.Client.Blazor.Host.OpenIdConnect)](https://www.nuget.org/packages/Recrovit.RecroGridFramework.Client.Blazor.Host.OpenIdConnect/) [![RGF.Client.Blazor.SessionAuth on NuGet](https://img.shields.io/nuget/v/Recrovit.RecroGridFramework.Client.Blazor.SessionAuth.svg?label=RGF.Client.Blazor.SessionAuth)](https://www.nuget.org/packages/Recrovit.RecroGridFramework.Client.Blazor.SessionAuth/) |
| Blazor components and client services | [![RGF.Client.Blazor on NuGet](https://img.shields.io/nuget/v/Recrovit.RecroGridFramework.Client.Blazor.svg?label=RGF.Client.Blazor)](https://www.nuget.org/packages/Recrovit.RecroGridFramework.Client.Blazor/) [![RGF.Client on NuGet](https://img.shields.io/nuget/v/Recrovit.RecroGridFramework.Client.svg?label=RGF.Client)](https://www.nuget.org/packages/Recrovit.RecroGridFramework.Client/) |
| Shared contracts | [![RGF.Abstraction on NuGet](https://img.shields.io/nuget/v/Recrovit.RecroGridFramework.Abstraction.svg?label=RGF.Abstraction)](https://www.nuget.org/packages/Recrovit.RecroGridFramework.Abstraction/) |

## Documentation

- [RecroGrid Framework](https://recrogridframework.com/)
- [Documentation](https://recrovit.github.io/recrogrid-framework-docs/)
- [API Reference](https://recrovit.github.io/recrogrid-framework-docs/api-reference/latest/api/)
- [Backend API configuration](https://recrovit.github.io/recrogrid-framework-docs/en/latest/docs/configuration/api/api-configuration.html)
- [Backend API authentication](https://recrovit.github.io/recrogrid-framework-docs/en/latest/docs/configuration/authentication/backend-api-authentication.html)
