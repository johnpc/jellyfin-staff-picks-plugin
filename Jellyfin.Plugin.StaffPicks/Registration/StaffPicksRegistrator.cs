using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Jellyfin.Plugin.StaffPicks.Picks;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.StaffPicks.Registration
{
    /// <summary>
    /// Wraps Jellyfin's <see cref="IUserViewManager"/> registration in <see cref="StaffPicksUserViewManager"/>.
    /// Plugin registrators run after the server registers its own services, so the descriptor we
    /// replace here is the real one and the real implementation type is still known.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public sealed class StaffPicksRegistrator : IPluginServiceRegistrator
    {
        /// <inheritdoc />
        public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
        {
            var existing = serviceCollection.LastOrDefault(d => d.ServiceType == typeof(IUserViewManager));
            var innerType = existing?.ImplementationType;
            if (innerType is null)
            {
                // Nothing to wrap (unexpected server shape). Leave the server untouched rather than guess.
                return;
            }

            serviceCollection.AddSingleton<IPickChildrenSource, LibraryChildrenSource>();
            serviceCollection.Replace(ServiceDescriptor.Singleton<IUserViewManager>(sp =>
                new StaffPicksUserViewManager(
                    (IUserViewManager)ActivatorUtilities.CreateInstance(sp, innerType),
                    sp.GetRequiredService<IPickChildrenSource>(),
                    Plugin.GetConfiguration,
                    sp.GetRequiredService<ILogger<StaffPicksUserViewManager>>())));
        }
    }
}
