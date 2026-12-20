using System.Collections.Generic;
using System.Linq;
using Jellyfin.Data.Enums;
using MediaBrowser.Controller.Entities;

namespace Jellyfin.Plugin.StaffPicks.Picks
{
    /// <summary>
    /// Picks the library type clients should render a collection-backed view as, from what the
    /// collection holds. Clients choose their library page layout from this value.
    /// </summary>
    public static class ViewTypeInference
    {
        /// <summary>
        /// Infers a view type: the majority kind wins, movies when empty or undecidable.
        /// </summary>
        /// <param name="items">The collection's members.</param>
        /// <returns>The collection type clients should use for the view.</returns>
        public static CollectionType Infer(IReadOnlyCollection<BaseItem> items)
        {
            if (items is null || items.Count == 0)
            {
                return CollectionType.movies;
            }

            return items
                .Select(i => TypeFor(i.GetBaseItemKind()))
                .GroupBy(t => t)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .First()
                .Key;
        }

        private static CollectionType TypeFor(BaseItemKind kind)
        {
            return kind switch
            {
                BaseItemKind.Series or BaseItemKind.Season or BaseItemKind.Episode => CollectionType.tvshows,
                BaseItemKind.MusicAlbum or BaseItemKind.MusicArtist or BaseItemKind.Audio => CollectionType.music,
                BaseItemKind.Book or BaseItemKind.AudioBook => CollectionType.books,
                BaseItemKind.MusicVideo => CollectionType.musicvideos,
                BaseItemKind.Photo or BaseItemKind.PhotoAlbum => CollectionType.photos,
                _ => CollectionType.movies,
            };
        }
    }
}
