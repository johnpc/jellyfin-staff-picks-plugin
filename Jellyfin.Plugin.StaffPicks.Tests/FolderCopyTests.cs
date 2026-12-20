using System;
using FluentAssertions;
using Jellyfin.Plugin.StaffPicks.Picks;
using MediaBrowser.Controller.Entities;
using Xunit;

namespace Jellyfin.Plugin.StaffPicks.Tests;

public class FolderCopyTests
{
    [Fact]
    public void CopyCarriesTheNewNameAndTheOriginalIdWithoutTouchingTheOriginal()
    {
        var original = new CollectionFolder { Id = Guid.NewGuid(), Name = "Movies", Path = "/config/root/default/Movies" };

        var copy = FolderCopy.Renamed(original, "Staff Picks");

        copy.Should().NotBeSameAs(original);
        copy.Should().BeOfType<CollectionFolder>();
        copy.Id.Should().Be(original.Id);
        copy.Path.Should().Be(original.Path);
        copy.Name.Should().Be("Staff Picks");
        original.Name.Should().Be("Movies");
    }

    [Fact]
    public void RejectsBlankNamesAndNullFolders()
    {
        var folder = new Folder { Id = Guid.NewGuid(), Name = "Movies" };

        ((Action)(() => FolderCopy.Renamed(folder, " "))).Should().Throw<ArgumentException>();
        ((Action)(() => FolderCopy.Renamed(null!, "x"))).Should().Throw<ArgumentNullException>();
    }
}
