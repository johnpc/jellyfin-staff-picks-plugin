using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Jellyfin.Plugin.StaffPicks.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.StaffPicks
{
    /// <summary>
    /// Staff Picks: replaces a library's "Latest" home row with a collection of the admin's choosing,
    /// on every client, by answering the server's own Latest Media query.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Plugin"/> class.
        /// </summary>
        /// <param name="applicationPaths">Instance of the <see cref="IApplicationPaths"/> interface.</param>
        /// <param name="xmlSerializer">Instance of the <see cref="IXmlSerializer"/> interface.</param>
        public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
            : base(applicationPaths, xmlSerializer)
        {
            Instance = this;
        }

        /// <summary>
        /// Gets the current plugin instance.
        /// </summary>
        public static Plugin? Instance { get; private set; }

        /// <inheritdoc />
        public override string Name => "Staff Picks";

        /// <inheritdoc />
        public override Guid Id => Guid.Parse("37fa54ba-4761-47a1-b417-3a94a67f42dd");

        /// <inheritdoc />
        public override string Description =>
            "Replace any library's Latest home row with a collection of your choosing, on every client.";

        /// <summary>
        /// Gets the current plugin configuration, or defaults if the plugin is not loaded.
        /// </summary>
        /// <returns>The active configuration.</returns>
        public static PluginConfiguration GetConfiguration()
        {
            return Instance?.Configuration ?? new PluginConfiguration();
        }

        /// <inheritdoc />
        public IEnumerable<PluginPageInfo> GetPages()
        {
            return new[]
            {
                new PluginPageInfo
                {
                    Name = Name,
                    EmbeddedResourcePath = $"{GetType().Namespace}.Configuration.configPage.html",
                },
            };
        }
    }
}
