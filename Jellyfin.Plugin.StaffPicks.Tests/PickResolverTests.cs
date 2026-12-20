using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.StaffPicks.Configuration;
using Jellyfin.Plugin.StaffPicks.Picks;
using MediaBrowser.Controller.Entities;
using Xunit;

namespace Jellyfin.Plugin.StaffPicks.Tests;

public class PickResolverTests
{
    private static readonly Func<BaseItem, bool> NeverPlayed = _ => false;

    [Fact]
    public void KeepsCollectionOrderAndWrapsEachItemAsItsOwnGroup()
    {
        var a = TestItems.Movie("Elf");
        var b = TestItems.Movie("Home Alone");
        var children = new List<BaseItem> { a, b };

        var result = PickResolver.Resolve(children, TestItems.Query(Guid.NewGuid()), PickOrder.CollectionOrder, NeverPlayed);

        result.Select(t => t.Item1).Should().ContainInOrder(a, b);
        result.Should().OnlyContain(t => t.Item2.Count == 1 && t.Item2[0] == t.Item1);
    }

    [Fact]
    public void HonorsLimitAndStartIndex()
    {
        var children = Enumerable.Range(0, 10).Select(i => (BaseItem)TestItems.Movie($"M{i}")).ToList();
        var query = TestItems.Query(Guid.NewGuid());
        query.Limit = 3;
        query.StartIndex = 2;

        var result = PickResolver.Resolve(children, query, PickOrder.CollectionOrder, NeverPlayed);

        result.Select(t => t.Item1.Name).Should().Equal("M2", "M3", "M4");
    }

    [Fact]
    public void FiltersPlayedWhenTheUserHidesPlayedFromLatest()
    {
        var seen = TestItems.Movie("Seen");
        var fresh = TestItems.Movie("Fresh");
        var query = TestItems.Query(Guid.NewGuid());
        query.IsPlayed = false;

        var result = PickResolver.Resolve(new List<BaseItem> { seen, fresh }, query, PickOrder.CollectionOrder, i => i == seen);

        result.Select(t => t.Item1).Should().Equal(fresh);
    }

    [Fact]
    public void FiltersByRequestedItemTypes()
    {
        var movie = TestItems.Movie("Movie");
        var series = TestItems.Series("Show");
        var query = TestItems.Query(Guid.NewGuid());
        query.IncludeItemTypes = new[] { BaseItemKind.Series };

        var result = PickResolver.Resolve(new List<BaseItem> { movie, series }, query, PickOrder.CollectionOrder, NeverPlayed);

        result.Select(t => t.Item1).Should().Equal(series);
    }

    [Fact]
    public void RecentlyAddedPutsNewestFirst()
    {
        var old = TestItems.Movie("Old", added: new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var mid = TestItems.Movie("Mid", added: new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var brandNew = TestItems.Movie("New", added: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        var result = PickResolver.Resolve(new List<BaseItem> { old, brandNew, mid }, TestItems.Query(Guid.NewGuid()), PickOrder.RecentlyAdded, NeverPlayed);

        result.Select(t => t.Item1).Should().Equal(brandNew, mid, old);
    }

    [Fact]
    public void ReleaseDatePutsNewestFirstAndUndatedLast()
    {
        var undated = TestItems.Movie("Undated");
        var classic = TestItems.Movie("Classic", premiere: new DateTime(1946, 12, 20, 0, 0, 0, DateTimeKind.Utc));
        var recent = TestItems.Movie("Recent", premiere: new DateTime(2023, 11, 10, 0, 0, 0, DateTimeKind.Utc));

        var result = PickResolver.Resolve(new List<BaseItem> { undated, classic, recent }, TestItems.Query(Guid.NewGuid()), PickOrder.ReleaseDate, NeverPlayed);

        result.Select(t => t.Item1).Should().Equal(recent, classic, undated);
    }

    [Fact]
    public void ShuffleUsesTheProvidedRandomAndKeepsEveryItem()
    {
        var children = Enumerable.Range(0, 20).Select(i => (BaseItem)TestItems.Movie($"M{i}")).ToList();
        var query = TestItems.Query(Guid.NewGuid());
        query.Limit = null;

        var first = PickResolver.Resolve(children, query, PickOrder.Shuffle, NeverPlayed, new Random(1));
        var again = PickResolver.Resolve(children, query, PickOrder.Shuffle, NeverPlayed, new Random(1));
        var other = PickResolver.Resolve(children, query, PickOrder.Shuffle, NeverPlayed, new Random(2));

        first.Select(t => t.Item1).Should().BeEquivalentTo(children);
        first.Select(t => t.Item1).Should().Equal(again.Select(t => t.Item1));
        other.Select(t => t.Item1).Should().NotEqual(first.Select(t => t.Item1));
    }

    [Fact]
    public void RejectsNullArguments()
    {
        var query = TestItems.Query(Guid.NewGuid());
        var act = () => PickResolver.Resolve(null!, query, PickOrder.CollectionOrder, NeverPlayed);
        act.Should().Throw<ArgumentNullException>();
    }
}
