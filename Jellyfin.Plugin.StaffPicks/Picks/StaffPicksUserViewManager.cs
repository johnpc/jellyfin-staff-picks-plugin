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
    /// Decorates Jellyfin's <see cref="IUserViewManager"/>. Every call passes straight through except
    /// <see cref="GetLatestItems"/> for a library the admin mapped to a collection, which answers with
    /// that collection's items instead. Clients never know: they asked for Latest and got cards.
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
            return _inner.GetUserViews(query);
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

            return PickResolver.Resolve(children, request, pick.Order, item => _children.IsPlayed(item, request.User));
        }
    }
}
