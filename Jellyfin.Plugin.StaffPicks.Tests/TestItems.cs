using System;
using Jellyfin.Database.Implementations.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Model.Querying;

namespace Jellyfin.Plugin.StaffPicks.Tests;

internal static class TestItems
{
    public static User User() => new("staff", "default", "default");

    public static Movie Movie(string name, DateTime? added = null, DateTime? premiere = null) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        DateCreated = added ?? new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        PremiereDate = premiere,
    };

    public static Series Series(string name) => new() { Id = Guid.NewGuid(), Name = name };

    public static LatestItemsQuery Query(Guid parentId, User? user = null) => new()
    {
        ParentId = parentId,
        User = user ?? User(),
        Limit = 16,
        GroupItems = true,
    };
}
