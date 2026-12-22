using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Recrovit.RecroGridFramework.Abstraction.Contracts.AI;
using Recrovit.RecroGridFramework.Core.Http;

namespace Recrovit.RecroGridFramework.Extensions;

// RGF-DOC: rgf.core.initialization
/// <summary>Initializes the base RGF services and Core features together.</summary>
public static class RgfCoreAspNetExtensions
{
#if DEBUG
    // Ez az alapérték kizárólag helyi fejlesztéshez való. A NuGet-csomag mindig Release buildből készül,
    // ezért a publikus dokumentáció a Release alapértékét ismerteti.
    internal const bool DefaultAllowSingleUserModeFromConfiguration = true;
#else
    internal const bool DefaultAllowSingleUserModeFromConfiguration = false;
#endif

    /// <summary>Initializes Core with the specified permission to enable single-user mode from configuration.</summary>
    /// <param name="builder">The application builder receiving the registrations.</param>
    /// <param name="allowSingleUserModeFromConfiguration">Whether configuration may enable single-user mode.</param>
    /// <returns>The supplied builder.</returns>
    public static WebApplicationBuilder AddRGF(WebApplicationBuilder builder, bool allowSingleUserModeFromConfiguration)
        => AddRGF(builder, allowSingleUserModeFromConfiguration, useLegacyAspNetIdentity: false);

    /// <summary>Initializes base RGF and Core features using the application configuration.</summary>
    /// <param name="builder">The application builder receiving the registrations.</param>
    /// <param name="allowSingleUserModeFromConfiguration">
    /// Whether the <c>Recrovit:RecroSec:SingleUserMode</c> setting may enable single-user mode.
    /// Defaults to <see langword="false"/>.
    /// A missing setting leaves single-user mode disabled.
    /// </param>
    /// <param name="useLegacyAspNetIdentity">Whether Legacy RecroSec resolves users from the application's ASP.NET Identity cookie.</param>
    /// <returns>The supplied builder.</returns>
    /// <remarks>Core features are registered once per service collection; the host owns the HTTP pipeline.</remarks>
    public static WebApplicationBuilder AddRGF(this WebApplicationBuilder builder,
        bool allowSingleUserModeFromConfiguration = DefaultAllowSingleUserModeFromConfiguration, bool useLegacyAspNetIdentity = false)
        => RgfBackendFeatureExtensions.AddRGF(builder, allowSingleUserModeFromConfiguration, useLegacyAspNetIdentity, new CoreFeature());

    /// <summary>Schedules Core initialization with the specified permission to enable single-user mode from configuration.</summary>
    /// <param name="builder">The web host builder receiving the service callback.</param>
    /// <param name="allowSingleUserModeFromConfiguration">Whether configuration may enable single-user mode.</param>
    /// <returns>The supplied builder.</returns>
    public static IWebHostBuilder AddRGF(IWebHostBuilder builder, bool allowSingleUserModeFromConfiguration)
        => AddRGF(builder, allowSingleUserModeFromConfiguration, useLegacyAspNetIdentity: false);

    /// <summary>Schedules base RGF and Core feature initialization for the web host.</summary>
    /// <param name="builder">The web host builder receiving the service callback.</param>
    /// <param name="allowSingleUserModeFromConfiguration">
    /// Whether the <c>Recrovit:RecroSec:SingleUserMode</c> setting may enable single-user mode.
    /// Defaults to <see langword="false"/>.
    /// A missing setting leaves single-user mode disabled.
    /// </param>
    /// <param name="useLegacyAspNetIdentity">Whether Legacy RecroSec resolves users from the application's ASP.NET Identity cookie.</param>
    /// <returns>The supplied builder.</returns>
    /// <remarks>Uses host configuration and the same enablement rules as the application-builder overload.</remarks>
    public static IWebHostBuilder AddRGF(this IWebHostBuilder builder,
        bool allowSingleUserModeFromConfiguration = DefaultAllowSingleUserModeFromConfiguration, bool useLegacyAspNetIdentity = false)
        => RgfBackendFeatureExtensions.AddRGF(builder, allowSingleUserModeFromConfiguration, useLegacyAspNetIdentity, new CoreFeature());

    private sealed class CoreFeature : IRgfBackendFeature
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            if (services.Any(descriptor => descriptor.ServiceType == typeof(CoreFeature))) return;
            services.AddSingleton(this);
            services.TryAddSingleton(new RgfCapabilitiesResponse(false) { AllowFilterToLower = RecroGrid.AllowFilterToLower });
            services.AddControllers().AddApplicationPart(typeof(RgfCapabilitiesController).Assembly);
        }
    }
}
