using System;
using System.Collections.Generic;
using System.Linq;
using Jellyfin.Plugin.StaffPicks.Configuration;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Model.Querying;

namespace Jellyfin.Plugin.StaffPicks.Picks
{
    /// <summary>
    /// Turns a collection's items into the shape the Latest Media endpoint expects, honoring the
    /// query's played filter, item-type filter and limit. Pure: no Jellyfin services involved.
    /// </summary>
    public static class PickResolver
    {
        /// <summary>
        /// Builds the Latest result for a pick.
        /// </summary>
        /// <param name="children">The collection's items, already filtered to what the user may see.</param>
        /// <param name="request">The Latest query the client sent.</param>
        /// <param name="order">The configured ordering.</param>
        /// <param name="isPlayed">Answers whether the requesting user has played an item.</param>
        /// <param name="random">Random source for <see cref="PickOrder.Shuffle"/>; defaults to <see cref="Random.Shared"/>.</param>
        /// <returns>One (item, [item]) tuple per row card, as the endpoint consumes them.</returns>
        public static List<Tuple<BaseItem, List<BaseItem>>> Resolve(
            IReadOnlyList<BaseItem> children,
            LatestItemsQuery request,
            PickOrder order,
            Func<BaseItem, bool> isPlayed,
            Random? random = null)
        {
            ArgumentNullException.ThrowIfNull(children);
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(isPlayed);

            IEnumerable<BaseItem> items = children;

            if (request.IncludeItemTypes is { Length: > 0 })
            {
                var kinds = request.IncludeItemTypes;
                items = items.Where(i => kinds.Contains(i.GetBaseItemKind()));
            }

            if (request.IsPlayed.HasValue)
            {
                var wantPlayed = request.IsPlayed.Value;
                items = items.Where(i => isPlayed(i) == wantPlayed);
            }

            items = Order(items, order, random ?? Random.Shared);

            if (request.StartIndex is > 0)
            {
                items = items.Skip(request.StartIndex.Value);
            }

            if (request.Limit is > 0)
            {
                items = items.Take(request.Limit.Value);
            }

            return items
                .Select(i => Tuple.Create(i, new List<BaseItem> { i }))
                .ToList();
        }

        private static IEnumerable<BaseItem> Order(IEnumerable<BaseItem> items, PickOrder order, Random random)
        {
            return order switch
            {
                PickOrder.Shuffle => items.OrderBy(_ => random.Next()),
                PickOrder.RecentlyAdded => items.OrderByDescending(i => i.DateCreated),
                PickOrder.ReleaseDate => items
                    .OrderByDescending(i => i.PremiereDate.HasValue)
                    .ThenByDescending(i => i.PremiereDate),
                _ => items,
            };
        }
    }
}
