using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Jellyfin.Data.Enums;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.StaffPicks.Configuration;
using Jellyfin.Plugin.StaffPicks.Picks;
using MediaBrowser.Controller.Dto;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Library;
using MediaBrowser.Model.Querying;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Jellyfin.Plugin.StaffPicks.Tests;

public class StaffPicksUserViewManagerTests
{
    private readonly IUserViewManager _inner = Substitute.For<IUserViewManager>();
    private readonly IPickChildrenSource _children = Substitute.For<IPickChildrenSource>();
    private readonly DtoOptions _options = new();
    private PluginConfiguration _config = new();

    private StaffPicksUserViewManager Subject() =>
        new(_inner, _children, () => _config, NullLogger<StaffPicksUserViewManager>.Instance);

    [Fact]
    public void PassesLatestThroughWhenNothingIsConfigured()
    {
        var query = TestItems.Query(Guid.NewGuid());
        var expected = new List<Tuple<BaseItem, List<BaseItem>>>();
        _inner.GetLatestItems(query, _options).Returns(expected);

        Subject().GetLatestItems(query, _options).Should().BeSameAs(expected);

        _children.DidNotReceiveWithAnyArgs().GetChildren(default, null!);
    }

    [Fact]
    public void PassesLatestThroughForLibrariesWithoutAPick()
    {
        var mapped = Guid.NewGuid();
        var other = Guid.NewGuid();
        _config = ConfigFor(mapped, Guid.NewGuid());
        var query = TestItems.Query(other);
        var expected = new List<Tuple<BaseItem, List<BaseItem>>>();
        _inner.GetLatestItems(query, _options).Returns(expected);

        Subject().GetLatestItems(query, _options).Should().BeSameAs(expected);
    }

    [Fact]
    public void AnswersLatestWithTheCollectionForAMappedLibrary()
    {
        var library = Guid.NewGuid();
        var collection = Guid.NewGuid();
        _config = ConfigFor(library, collection);
        var query = TestItems.Query(library);
        var elf = TestItems.Movie("Elf");
        var carol = TestItems.Movie("A Christmas Carol");
        _children.GetChildren(collection, query.User).Returns(new List<BaseItem> { elf, carol });

        var result = Subject().GetLatestItems(query, _options);

        result.Select(t => t.Item1).Should().Equal(elf, carol);
        _inner.DidNotReceiveWithAnyArgs().GetLatestItems(null!, null!);
    }

    [Fact]
    public void ShowsPlayedItemsByDefaultEvenWhenTheUserHidesThemFromLatest()
    {
        var library = Guid.NewGuid();
        var collection = Guid.NewGuid();
        _config = ConfigFor(library, collection);
        var query = TestItems.Query(library);
        query.IsPlayed = false;
        var seen = TestItems.Movie("Seen");
        _children.GetChildren(collection, query.User).Returns(new List<BaseItem> { seen });
        _children.IsPlayed(seen, query.User).Returns(true);

        var result = Subject().GetLatestItems(query, _options);

        result.Select(t => t.Item1).Should().Equal(seen);
    }

    [Fact]
    public void AsksTheSourceForPlayedStateWhenTheQueryFiltersIt()
    {
        var library = Guid.NewGuid();
        var collection = Guid.NewGuid();
        _config = ConfigFor(library, collection);
        _config.Picks[0].IncludePlayed = false;
        var query = TestItems.Query(library);
        query.IsPlayed = false;
        var seen = TestItems.Movie("Seen");
        var fresh = TestItems.Movie("Fresh");
        _children.GetChildren(collection, query.User).Returns(new List<BaseItem> { seen, fresh });
        _children.IsPlayed(seen, query.User).Returns(true);
        _children.IsPlayed(fresh, query.User).Returns(false);

        var result = Subject().GetLatestItems(query, _options);

        result.Select(t => t.Item1).Should().Equal(fresh);
    }

    [Fact]
    public void FallsBackToLatestWhenTheCollectionIsGone()
    {
        var library = Guid.NewGuid();
        var collection = Guid.NewGuid();
        _config = ConfigFor(library, collection);
        var query = TestItems.Query(library);
        _children.GetChildren(collection, query.User).Returns((IReadOnlyList<BaseItem>?)null);
        var expected = new List<Tuple<BaseItem, List<BaseItem>>>();
        _inner.GetLatestItems(query, _options).Returns(expected);

        Subject().GetLatestItems(query, _options).Should().BeSameAs(expected);
    }

    [Fact]
    public void FallsBackToLatestWhenTheQueryHasNoUser()
    {
        var library = Guid.NewGuid();
        _config = ConfigFor(library, Guid.NewGuid());
        var query = new LatestItemsQuery { ParentId = library };
        var expected = new List<Tuple<BaseItem, List<BaseItem>>>();
        _inner.GetLatestItems(query, _options).Returns(expected);

        Subject().GetLatestItems(query, _options).Should().BeSameAs(expected);
    }

    [Fact]
    public void DelegatesTheOtherViewCalls()
    {
        var viewQuery = new UserViewQuery { User = TestItems.User() };
        var views = Array.Empty<Folder>();
        _inner.GetUserViews(viewQuery).Returns(views);
        var sub = new UserView();
        var parent = Guid.NewGuid();
        _inner.GetUserSubView(parent, CollectionType.movies, "key", "sort").Returns(sub);

        var subject = Subject();

        subject.GetUserViews(viewQuery).Should().BeSameAs(views);
        subject.GetUserSubView(parent, CollectionType.movies, "key", "sort").Should().BeSameAs(sub);
    }

    [Fact]
    public void RenamesOnlyTheMappedViewWhenThePickHasATitle()
    {
        var movies = new CollectionFolder { Id = Guid.NewGuid(), Name = "Movies" };
        var shows = new CollectionFolder { Id = Guid.NewGuid(), Name = "Shows" };
        _config = ConfigFor(movies.Id, Guid.NewGuid());
        _config.Picks[0].Title = "  Staff Picks ";
        var viewQuery = new UserViewQuery { User = TestItems.User() };
        _inner.GetUserViews(viewQuery).Returns(new Folder[] { movies, shows });

        var views = Subject().GetUserViews(viewQuery);

        views.Select(v => v.Name).Should().Equal("Staff Picks", "Shows");
        views[0].Id.Should().Be(movies.Id);
        views[0].Should().NotBeSameAs(movies);
        views[1].Should().BeSameAs(shows);
        movies.Name.Should().Be("Movies");
    }

    [Fact]
    public void LeavesViewsAloneWhenThePickHasNoTitle()
    {
        var movies = new CollectionFolder { Id = Guid.NewGuid(), Name = "Movies" };
        _config = ConfigFor(movies.Id, Guid.NewGuid());
        var viewQuery = new UserViewQuery { User = TestItems.User() };
        _inner.GetUserViews(viewQuery).Returns(new Folder[] { movies });

        var views = Subject().GetUserViews(viewQuery);

        views[0].Should().BeSameAs(movies);
    }

    [Fact]
    public void PutsAViewPerStandalonePickFirstAndSkipsDuplicatesAndMissingCollections()
    {
        var movies = new CollectionFolder { Id = Guid.NewGuid(), Name = "Movies" };
        var christmas = Guid.NewGuid();
        var gone = Guid.NewGuid();
        _config = new PluginConfiguration
        {
            Picks = new[]
            {
                new StaffPick { CollectionId = christmas.ToString("N"), Title = "Staff Picks" },
                new StaffPick { CollectionId = christmas.ToString("N"), Title = "Duplicate" },
                new StaffPick { CollectionId = gone.ToString("N"), Title = "Gone" },
            },
        };
        var viewQuery = new UserViewQuery { User = TestItems.User() };
        _inner.GetUserViews(viewQuery).Returns(new Folder[] { movies });
        var synthetic = new UserView { Id = christmas, Name = "Staff Picks" };
        _children.CreateCollectionView(christmas, "Staff Picks", viewQuery.User).Returns(synthetic);
        _children.CreateCollectionView(gone, "Gone", viewQuery.User).Returns((Folder?)null);

        var views = Subject().GetUserViews(viewQuery);

        views.Should().Equal(synthetic, movies);
        _children.Received(1).CreateCollectionView(christmas, Arg.Any<string?>(), viewQuery.User);
    }

    [Fact]
    public void PutsStandaloneViewsLastWhenConfigured()
    {
        var movies = new CollectionFolder { Id = Guid.NewGuid(), Name = "Movies" };
        var christmas = Guid.NewGuid();
        _config = new PluginConfiguration
        {
            StandaloneViewsFirst = false,
            Picks = new[] { new StaffPick { CollectionId = christmas.ToString("N"), Title = "Staff Picks" } },
        };
        var viewQuery = new UserViewQuery { User = TestItems.User() };
        _inner.GetUserViews(viewQuery).Returns(new Folder[] { movies });
        var synthetic = new UserView { Id = christmas, Name = "Staff Picks" };
        _children.CreateCollectionView(christmas, "Staff Picks", viewQuery.User).Returns(synthetic);

        Subject().GetUserViews(viewQuery).Should().Equal(movies, synthetic);
    }

    [Fact]
    public void AnswersLatestForAStandaloneViewWithTheCollection()
    {
        var christmas = Guid.NewGuid();
        _config = new PluginConfiguration
        {
            Picks = new[] { new StaffPick { CollectionId = christmas.ToString("N"), Title = "Staff Picks" } },
        };
        var query = TestItems.Query(christmas);
        var elf = TestItems.Movie("Elf");
        _children.GetChildren(christmas, query.User).Returns(new List<BaseItem> { elf });

        var result = Subject().GetLatestItems(query, _options);

        result.Select(t => t.Item1).Should().Equal(elf);
    }

    [Fact]
    public void RejectsANullQuery()
    {
        var act = () => Subject().GetLatestItems(null!, _options);
        act.Should().Throw<ArgumentNullException>();
    }

    private static PluginConfiguration ConfigFor(Guid library, Guid collection) => new()
    {
        Picks = new[]
        {
            new StaffPick { LibraryId = library.ToString("N"), CollectionId = collection.ToString("N") },
        },
    };
}
