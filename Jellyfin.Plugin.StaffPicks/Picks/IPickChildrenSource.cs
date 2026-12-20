using System;
using System.Collections.Generic;
using Jellyfin.Database.Implementations.Entities;
using MediaBrowser.Controller.Entities;

namespace Jellyfin.Plugin.StaffPicks.Picks
{
    /// <summary>
    /// The thin seam between the pick logic and Jellyfin's library: fetches a collection's items as
    /// the given user may see them, and answers per-user played state.
    /// </summary>
    public interface IPickChildrenSource
    {
        /// <summary>
        /// Gets the items of a collection visible to a user.
        /// </summary>
        /// <param name="collectionId">The box set id.</param>
        /// <param name="user">The requesting user.</param>
        /// <returns>The visible items, or null when the collection does not exist.</returns>
        IReadOnlyList<BaseItem>? GetChildren(Guid collectionId, User user);

        /// <summary>
        /// Builds a view that stands for a collection: same id as the collection (so browsing and
        /// images resolve to it), the given name, and a view type inferred from its members.
        /// </summary>
        /// <param name="collectionId">The box set id.</param>
        /// <param name="title">The view name; null or blank uses the collection's own name.</param>
        /// <param name="user">The user the views are for.</param>
        /// <returns>The view, or null when the collection does not exist or the user may not see it.</returns>
        Folder? CreateCollectionView(Guid collectionId, string? title, User user);

        /// <summary>
        /// Gets whether a user has played an item.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="user">The user.</param>
        /// <returns>True when the item is marked played for that user.</returns>
        bool IsPlayed(BaseItem item, User user);
    }
}
