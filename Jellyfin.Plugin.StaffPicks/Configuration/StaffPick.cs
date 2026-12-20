namespace Jellyfin.Plugin.StaffPicks.Configuration
{
    /// <summary>
    /// One pick. With a <see cref="LibraryId"/>, that library's Latest row shows the items of
    /// <see cref="CollectionId"/>. With no library, the collection gets a row of its own: the plugin
    /// adds a view named <see cref="Title"/> to the user's views, whose Latest row is the collection.
    /// Ids are stored as strings because Jellyfin serializes plugin configuration as XML and the
    /// dashboard sends ids in whatever Guid format the API returned them in.
    /// </summary>
    public class StaffPick
    {
        /// <summary>
        /// Gets or sets the library (virtual folder) whose Latest row is replaced. Empty means the
        /// collection gets a view, and a row, of its own instead.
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

        /// <summary>
        /// Gets or sets the name clients show for the view, so the row reads "Recently Added in
        /// {Title}". For a library pick, empty keeps the library's real name; for a standalone pick,
        /// empty uses the collection's name. Clients use the same name for the view's home tile and
        /// sidebar entry.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the row ignores the user's "hide played items in
        /// Recently Added" setting and shows watched items too. A picks row is a recommendation, not
        /// a what's-new list, so this defaults to on.
        /// </summary>
        public bool IncludePlayed { get; set; } = true;

        /// <summary>
        /// Gets a value indicating whether this pick adds a view of its own rather than replacing a
        /// library's row.
        /// </summary>
        public bool IsStandalone => string.IsNullOrWhiteSpace(LibraryId);
    }
}
