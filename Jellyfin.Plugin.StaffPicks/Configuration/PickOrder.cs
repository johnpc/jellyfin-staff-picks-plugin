namespace Jellyfin.Plugin.StaffPicks.Configuration
{
    /// <summary>
    /// How a pick's collection items are ordered in the home row.
    /// </summary>
    public enum PickOrder
    {
        /// <summary>
        /// The order the collection itself returns its items in.
        /// </summary>
        CollectionOrder = 0,

        /// <summary>
        /// A fresh random order on every request, so the row changes between visits.
        /// </summary>
        Shuffle = 1,

        /// <summary>
        /// Most recently added to the library first (what the Latest row normally shows).
        /// </summary>
        RecentlyAdded = 2,

        /// <summary>
        /// Newest release first, by premiere date; items without a date go last.
        /// </summary>
        ReleaseDate = 3,
    }
}
