using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Jellyfin.Database.Implementations.Entities;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Library;

namespace Jellyfin.Plugin.StaffPicks.Picks
{
    /// <summary>
    /// <see cref="IPickChildrenSource"/> backed by Jellyfin's library manager.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public sealed class LibraryChildrenSource : IPickChildrenSource
    {
        private readonly ILibraryManager _libraryManager;
        private readonly IUserDataManager _userDataManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryChildrenSource"/> class.
        /// </summary>
        /// <param name="libraryManager">Jellyfin's library manager.</param>
        /// <param name="userDataManager">Jellyfin's per-user item data (played state).</param>
        public LibraryChildrenSource(ILibraryManager libraryManager, IUserDataManager userDataManager)
        {
            _libraryManager = libraryManager;
            _userDataManager = userDataManager;
        }

        /// <inheritdoc />
        public IReadOnlyList<BaseItem>? GetChildren(Guid collectionId, User user)
        {
            if (_libraryManager.GetItemById(collectionId) is not BoxSet boxSet)
            {
                return null;
            }

            // Linked children are the collection's members, filtered to what this user may see
            // (library access and parental controls).
            return boxSet.GetLinkedChildren(user);
        }

        /// <inheritdoc />
        public Folder? CreateCollectionView(Guid collectionId, string? title, User user)
        {
            if (_libraryManager.GetItemById(collectionId) is not BoxSet boxSet || !boxSet.IsVisibleStandalone(user))
            {
                return null;
            }

            var name = string.IsNullOrWhiteSpace(title) ? boxSet.Name : title.Trim();
            return new UserView
            {
                Id = boxSet.Id,
                Name = name,
                ForcedSortName = name,
                ViewType = ViewTypeInference.Infer(boxSet.GetLinkedChildren()),
                ImageInfos = boxSet.ImageInfos,
                DateCreated = boxSet.DateCreated,
                DateModified = boxSet.DateModified,
                Path = boxSet.Path,
            };
        }

        /// <inheritdoc />
        public bool IsPlayed(BaseItem item, User user)
        {
            var userData = _userDataManager.GetUserData(user, item);
            return userData is not null && item.IsPlayed(user, userData);
        }
    }
}
