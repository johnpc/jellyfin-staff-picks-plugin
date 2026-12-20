namespace Jellyfin.Plugin.StaffPicks.Configuration
{
    /// <summary>
    /// One mapping: the Latest row of <see cref="LibraryId"/> shows the items of <see cref="CollectionId"/>.
    /// Ids are stored as strings because Jellyfin serializes plugin configuration as XML and the
    /// dashboard sends ids in whatever Guid format the API returned them in.
    /// </summary>
    public class StaffPick
    {
        /// <summary>
        /// Gets or sets the library (virtual folder) whose Latest row is replaced.
        /// </summary>
        public string LibraryId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the collection (box set) whose items fill the row.
        /// </summary>
        public string CollectionId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets how the collection's items are ordered in the row.
        /// </summary>
        public PickOrder Order { get; set; }
    }
}
