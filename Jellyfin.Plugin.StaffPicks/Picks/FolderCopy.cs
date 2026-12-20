using System;
using System.Reflection;
using MediaBrowser.Controller.Entities;

namespace Jellyfin.Plugin.StaffPicks.Picks
{
    /// <summary>
    /// Makes a renamed shallow copy of a library folder. The folders Jellyfin returns from
    /// GetUserViews are the live, cached library items; renaming one of those in place would leak
    /// into every other code path and could be persisted by the next library save. A copy is seen
    /// only by the one response being built.
    /// </summary>
    public static class FolderCopy
    {
        private static readonly MethodInfo CloneMethod =
            typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic)!;

        /// <summary>
        /// Returns a shallow copy of <paramref name="folder"/> with a different display name. Same id,
        /// same images, same type; only the name (and therefore its derived sort name) differs.
        /// </summary>
        /// <param name="folder">The library folder to copy.</param>
        /// <param name="name">The name the copy should carry.</param>
        /// <returns>The renamed copy; the original is untouched.</returns>
        public static Folder Renamed(Folder folder, string name)
        {
            ArgumentNullException.ThrowIfNull(folder);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            var copy = (Folder)CloneMethod.Invoke(folder, null)!;
            copy.Name = name;
            return copy;
        }
    }
}
