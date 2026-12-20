using System;
using System.Collections.Generic;
using FluentAssertions;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.StaffPicks.Picks;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Audio;
using Xunit;

namespace Jellyfin.Plugin.StaffPicks.Tests;

public class ViewTypeInferenceTests
{
    [Fact]
    public void EmptyIsMovies()
    {
        ViewTypeInference.Infer(Array.Empty<BaseItem>()).Should().Be(CollectionType.movies);
        ViewTypeInference.Infer(null!).Should().Be(CollectionType.movies);
    }

    [Fact]
    public void MajorityKindWins()
    {
        var items = new List<BaseItem> { TestItems.Movie("A"), TestItems.Movie("B"), TestItems.Series("S") };
        ViewTypeInference.Infer(items).Should().Be(CollectionType.movies);

        items = new List<BaseItem> { TestItems.Series("S1"), TestItems.Series("S2"), TestItems.Movie("A") };
        ViewTypeInference.Infer(items).Should().Be(CollectionType.tvshows);
    }

    [Fact]
    public void MusicAndBooksMapToTheirLibraryTypes()
    {
        ViewTypeInference.Infer(new List<BaseItem> { new MusicAlbum { Id = Guid.NewGuid(), Name = "Album" } }).Should().Be(CollectionType.music);
        ViewTypeInference.Infer(new List<BaseItem> { new Book { Id = Guid.NewGuid(), Name = "Book" } }).Should().Be(CollectionType.books);
    }
}
