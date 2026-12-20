using System;
using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.StaffPicks.Configuration
{
    /// <summary>
    /// Plugin configuration. Empty by default, which means every library keeps its normal Latest row.
    /// </summary>
    public class PluginConfiguration : BasePluginConfiguration
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PluginConfiguration"/> class.
        /// </summary>
        public PluginConfiguration()
        {
            Picks = Array.Empty<StaffPick>();
        }

        /// <summary>
        /// Gets or sets the library-to-collection mappings. At most one per library is honored.
        /// </summary>
        public StaffPick[] Picks { get; set; }

        /// <summary>
        /// Finds the pick configured for a library, if any.
        /// </summary>
        /// <param name="libraryId">The library (view) id a client asked Latest for.</param>
        /// <returns>The matching pick, or null when the library keeps its normal Latest row.</returns>
        public StaffPick? FindPick(Guid libraryId)
        {
            if (libraryId == Guid.Empty)
            {
                return null;
            }

            foreach (var pick in Picks)
            {
                if (Guid.TryParse(pick.LibraryId, out var id) && id == libraryId
                    && Guid.TryParse(pick.CollectionId, out var collection) && collection != Guid.Empty)
                {
                    return pick;
                }
            }

            return null;
        }
    }
}
