using System;
using System.Collections.Generic;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.StaffPicks.Configuration;
using MediaBrowser.Controller.Dto;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Library;
using MediaBrowser.Model.Querying;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.StaffPicks.Picks
{
    /// <summary>
    /// Decorates Jellyfin's <see cref="IUserViewManager"/>. Calls pass straight through except where
    /// the admin configured a pick: <see cref="GetLatestItems"/> for a pick's view answers with the
    /// collection's items, and <see cref="GetUserViews"/> renames a mapped library when the pick has a
    /// title and appends a view per standalone pick, so clients show "Recently Added in {Title}".
    /// </summary>
    public sealed class StaffPicksUserViewManager : IUserViewManager
    {
        private readonly IUserViewManager _inner;
        private readonly IPickChildrenSource _children;
        private readonly Func<PluginConfiguration> _configuration;
        private readonly ILogger<StaffPicksUserViewManager> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="StaffPicksUserViewManager"/> class.
        /// </summary>
        /// <param name="inner">Jellyfin's own user view manager.</param>
        /// <param name="children">Collection items and played state.</param>
        /// <param name="configuration">Returns the live plugin configuration.</param>
        /// <param name="logger">Logger.</param>
        public StaffPicksUserViewManager(
            IUserViewManager inner,
            IPickChildrenSource children,
            Func<PluginConfiguration> configuration,
            ILogger<StaffPicksUserViewManager> logger)
        {
            _inner = inner;
            _children = children;
            _configuration = configuration;
            _logger = logger;
        }

        /// <inheritdoc />
        public Folder[] GetUserViews(UserViewQuery query)
        {
            ArgumentNullException.ThrowIfNull(query);
            var views = _inner.GetUserViews(query);
            var configuration = _configuration();
            if (configuration.Picks.Length == 0)
            {
                return views;
            }

            // Clients lay out tiles, sidebar entries and "Recently Added in" rows in the order views
            // arrive, so the admin chooses whether standalone picks lead or trail the libraries.
            var standalone = new List<Folder>();
            foreach (var (pick, collectionId) in configuration.StandalonePicks())
            {
                if (standalone.Exists(v => v.Id == collectionId) || Array.Exists(views, v => v.Id == collectionId))
                {
                    continue;
                }

                var view = query.User is null ? null : _children.CreateCollectionView(collectionId, pick.Title, query.User);
                if (view is null)
                {
                    _logger.LogDebug("Staff Picks: standalone collection {CollectionId} is missing or not visible to this user; skipping its view", collectionId);
                    continue;
                }

                standalone.Add(view);
            }

            var result = new List<Folder>(views.Length + standalone.Count);
            if (configuration.StandaloneViewsFirst)
            {
                result.AddRange(standalone);
            }

            foreach (var view in views)
            {
                var pick = configuration.FindPick(view.Id);
                result.Add(pick is { IsStandalone: false } && !string.IsNullOrWhiteSpace(pick.Title)
                    ? FolderCopy.Renamed(view, pick.Title.Trim())
                    : view);
            }

            if (!configuration.StandaloneViewsFirst)
            {
                result.AddRange(standalone);
            }

            return result.ToArray();
        }

        /// <inheritdoc />
        public UserView GetUserSubView(Guid parentId, CollectionType? type, string localizationKey, string sortName)
        {
            return _inner.GetUserSubView(parentId, type, localizationKey, sortName);
        }

        /// <inheritdoc />
        public List<Tuple<BaseItem, List<BaseItem>>> GetLatestItems(LatestItemsQuery request, DtoOptions options)
        {
            ArgumentNullException.ThrowIfNull(request);

            var pick = _configuration().FindPick(request.ParentId);
            if (pick is null || request.User is null)
            {
                return _inner.GetLatestItems(request, options);
            }

            var collectionId = Guid.Parse(pick.CollectionId);
            var children = _children.GetChildren(collectionId, request.User);
            if (children is null)
            {
                _logger.LogWarning(
                    "Staff Picks: collection {CollectionId} mapped to library {LibraryId} no longer exists; showing the normal Latest row",
                    collectionId,
                    request.ParentId);
                return _inner.GetLatestItems(request, options);
            }

            if (pick.IncludePlayed)
            {
                request.IsPlayed = null;
            }

            return PickResolver.Resolve(children, request, pick.Order, item => _children.IsPlayed(item, request.User));
        }
    }
}
