using System;
using System.Collections.Generic;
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
            StandaloneViewsFirst = true;
        }

        /// <summary>
        /// Gets or sets the library-to-collection mappings. At most one per library is honored.
        /// </summary>
        public StaffPick[] Picks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether standalone views go before the user's libraries
        /// (true) or after them (false). Clients lay out tiles, sidebar entries and "Recently Added
        /// in" rows in this single order, so it moves all three together.
        /// </summary>
        public bool StandaloneViewsFirst { get; set; }

        /// <summary>
        /// Finds the pick that answers for a view id: a library pick whose library this is, or a
        /// standalone pick whose collection this is (standalone views carry the collection's id).
        /// </summary>
        /// <param name="viewId">The view id a client asked Latest for.</param>
        /// <returns>The matching pick, or null when the view keeps its normal Latest row.</returns>
        public StaffPick? FindPick(Guid viewId)
        {
            if (viewId == Guid.Empty)
            {
                return null;
            }

            foreach (var pick in Picks)
            {
                if (!Guid.TryParse(pick.CollectionId, out var collection) || collection == Guid.Empty)
                {
                    continue;
                }

                if (pick.IsStandalone ? collection == viewId : Guid.TryParse(pick.LibraryId, out var id) && id == viewId)
                {
                    return pick;
                }
            }

            return null;
        }

        /// <summary>
        /// Gets the standalone picks with a usable collection id, in configured order.
        /// </summary>
        /// <returns>Each standalone pick paired with its parsed collection id.</returns>
        public IEnumerable<(StaffPick Pick, Guid CollectionId)> StandalonePicks()
        {
            foreach (var pick in Picks)
            {
                if (pick.IsStandalone && Guid.TryParse(pick.CollectionId, out var collection) && collection != Guid.Empty)
                {
                    yield return (pick, collection);
                }
            }
        }
    }
}
