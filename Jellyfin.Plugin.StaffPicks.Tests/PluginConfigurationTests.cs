using System;
using System.IO;
using System.Xml.Serialization;
using FluentAssertions;
using Jellyfin.Plugin.StaffPicks.Configuration;
using Xunit;

namespace Jellyfin.Plugin.StaffPicks.Tests;

public class PluginConfigurationTests
{
    [Fact]
    public void DefaultsToNoPicks()
    {
        var config = new PluginConfiguration();

        config.Picks.Should().BeEmpty();
        config.StandaloneViewsFirst.Should().BeTrue();
        config.FindPick(Guid.NewGuid()).Should().BeNull();
    }

    [Fact]
    public void FindsAPickByLibraryIdInEitherGuidFormat()
    {
        var library = Guid.NewGuid();
        var collection = Guid.NewGuid();
        var config = new PluginConfiguration
        {
            Picks = new[]
            {
                new StaffPick { LibraryId = library.ToString("N"), CollectionId = collection.ToString("D"), Order = PickOrder.Shuffle },
            },
        };

        var pick = config.FindPick(library);

        pick.Should().NotBeNull();
        pick!.Order.Should().Be(PickOrder.Shuffle);
        Guid.Parse(pick.CollectionId).Should().Be(collection);
    }

    [Fact]
    public void IgnoresPicksWithUnparseableOrEmptyIds()
    {
        var library = Guid.NewGuid();
        var config = new PluginConfiguration
        {
            Picks = new[]
            {
                new StaffPick { LibraryId = library.ToString("N"), CollectionId = string.Empty },
                new StaffPick { LibraryId = "not-a-guid", CollectionId = Guid.NewGuid().ToString("N") },
            },
        };

        config.FindPick(library).Should().BeNull();
        config.FindPick(Guid.Empty).Should().BeNull();
    }

    [Fact]
    public void StandalonePicksAnswerForTheirCollectionIdAndAreEnumerated()
    {
        var collection = Guid.NewGuid();
        var config = new PluginConfiguration
        {
            Picks = new[]
            {
                new StaffPick { LibraryId = string.Empty, CollectionId = collection.ToString("N"), Title = "Staff Picks" },
                new StaffPick { LibraryId = string.Empty, CollectionId = "junk" },
            },
        };

        config.FindPick(collection).Should().NotBeNull();
        config.FindPick(collection)!.IsStandalone.Should().BeTrue();
        config.StandalonePicks().Should().ContainSingle().Which.CollectionId.Should().Be(collection);
    }

    [Fact]
    public void RoundTripsThroughXmlLikeJellyfinDoes()
    {
        var original = new PluginConfiguration
        {
            Picks = new[]
            {
                new StaffPick { LibraryId = Guid.NewGuid().ToString("N"), CollectionId = Guid.NewGuid().ToString("N"), Order = PickOrder.ReleaseDate },
            },
        };
        var serializer = new XmlSerializer(typeof(PluginConfiguration));
        using var writer = new StringWriter();
        serializer.Serialize(writer, original);
        using var reader = new StringReader(writer.ToString());

        var restored = (PluginConfiguration)serializer.Deserialize(reader)!;

        restored.Picks.Should().BeEquivalentTo(original.Picks);
    }
}
