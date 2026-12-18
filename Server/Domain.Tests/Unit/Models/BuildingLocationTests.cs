// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Domain.Models;
using Gaeco.MapViewer.Domain.Tests.Shared.Builders;
using Gaeco.MapViewer.Domain.Tests.Shared.Helpers;
using Shouldly;

namespace Gaeco.MapViewer.Domain.Tests.Unit.Models;

/// <summary>
/// The projected building row.
/// </summary>
/// <remarks>
/// A plain data holder, keyed by the use case and the building's node id.
/// </remarks>
public class BuildingLocationTests
{
    /// <summary>A building with the values a test cares about and defaults for the rest.</summary>
    private static BuildingLocation CreateBuilding(
        string name = "Test Building",
        DateTimeOffset? updatedAt = null)
    {
        var builder = BuildingLocationDomainBuilder
            .Create()
            .SetName(name)
            .SetCoordinates(
                DomainTestHelpers.TestCoordinates.Berlin.Lat,
                DomainTestHelpers.TestCoordinates.Berlin.Lon);

        if (updatedAt is not null)
            builder = builder.SetUpdatedAt(updatedAt.Value);

        return builder.Build();
    }

    [Fact]
    public void Id_Should_BeTheNodeId_So_ALinkMeansTheSameThingEverywhere()
    {
        // The key is the identifier the whole platform knows the building by, not something this
        // service made up. A link to a building therefore resolves against the graph as well.
        // Arrange
        var nodeId = Guid.NewGuid().ToString();

        // Act
        var building = BuildingLocationDomainBuilder.WithId(nodeId).Build();

        // Assert
        building.Id.ShouldBe(nodeId);
    }

    [Fact]
    public void AddressId_Should_NameTheNodeThatPlacesTheBuilding()
    {
        // Arrange
        var addressId = Guid.NewGuid().ToString();

        // Act
        var building = BuildingLocationDomainBuilder.Create().SetAddressId(addressId).Build();

        // Assert
        building.AddressId.ShouldBe(addressId);
    }

    [Fact]
    public void Description_Should_DefaultToEmpty_When_NothingSuppliedOne()
    {
        // Act
        var building = BuildingLocationDomainBuilder.Create().Build();

        // Assert
        building.Description.ShouldBe(string.Empty);
    }

    [Fact]
    public void Properties_Should_HandleUnicodeNames_When_ValidUnicodeProvided()
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder
            .Create()
            .SetName(DomainTestHelpers.BuildingNames.UnicodeBuilding)
            .Build();

        // Assert
        building.Name.ShouldBe(DomainTestHelpers.BuildingNames.UnicodeBuilding);
    }

    [Fact]
    public void Properties_Should_HandleEmojiNames_When_ValidEmojiProvided()
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder
            .Create()
            .SetName(DomainTestHelpers.BuildingNames.EmojiBuildingName)
            .Build();

        // Assert
        building.Name.ShouldBe(DomainTestHelpers.BuildingNames.EmojiBuildingName);
    }

    [Theory]
    [InlineData(-90.0)]
    [InlineData(-45.0)]
    [InlineData(0.0)]
    [InlineData(45.0)]
    [InlineData(90.0)]
    public void Latitude_Should_AcceptValidValues_When_WithinValidRange(double latitude)
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder
            .Create()
            .SetLatitude(latitude)
            .Build();

        // Assert
        building.Latitude.ShouldBe(latitude);
        DomainTestHelpers.IsValidLatitude(building.Latitude).ShouldBeTrue();
    }

    [Theory]
    [InlineData(-180.0)]
    [InlineData(-90.0)]
    [InlineData(0.0)]
    [InlineData(90.0)]
    [InlineData(180.0)]
    public void Longitude_Should_AcceptValidValues_When_WithinValidRange(double longitude)
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder
            .Create()
            .SetLongitude(longitude)
            .Build();

        // Assert
        building.Longitude.ShouldBe(longitude);
        DomainTestHelpers.IsValidLongitude(building.Longitude).ShouldBeTrue();
    }

    [Fact]
    public void Coordinates_Should_HandleNorthPole_When_ExtremeLatitudeProvided()
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder.AtNorthPole().Build();

        // Assert
        building.Latitude.ShouldBe(DomainTestHelpers.MaxLatitude);
        building.Longitude.ShouldBe(0.0);
        DomainTestHelpers.AreValidCoordinates(building.Latitude, building.Longitude).ShouldBeTrue();
    }

    [Fact]
    public void Coordinates_Should_HandleSouthPole_When_ExtremeLatitudeProvided()
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder.AtSouthPole().Build();

        // Assert
        building.Latitude.ShouldBe(DomainTestHelpers.MinLatitude);
        building.Longitude.ShouldBe(0.0);
        DomainTestHelpers.AreValidCoordinates(building.Latitude, building.Longitude).ShouldBeTrue();
    }

    [Fact]
    public void Coordinates_Should_HandleDateLine_When_ExtremeLongitudeProvided()
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder.AtDateLine().Build();

        // Assert
        building.Latitude.ShouldBe(0.0);
        building.Longitude.ShouldBe(DomainTestHelpers.MaxLongitude);
        DomainTestHelpers.AreValidCoordinates(building.Latitude, building.Longitude).ShouldBeTrue();
    }

    [Fact]
    public void Coordinates_Should_HandlePrimeMeridian_When_ZeroCoordinatesProvided()
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder.AtPrimeMeridian().Build();

        // Assert
        building.Latitude.ShouldBe(0.0);
        building.Longitude.ShouldBe(0.0);
        DomainTestHelpers.AreValidCoordinates(building.Latitude, building.Longitude).ShouldBeTrue();
    }

    [Fact]
    public void UpdatedAt_Should_AcceptATimestamp()
    {
        // Arrange
        var testTime = new DateTimeOffset(2024, 6, 15, 14, 30, 45, TimeSpan.Zero);

        // Act
        var building = BuildingLocationDomainBuilder
            .Create()
            .SetUpdatedAt(testTime)
            .Build();

        // Assert
        building.UpdatedAt.ShouldBe(testTime);
    }

    [Fact]
    public void UpdatedAt_Should_AcceptMinValue()
    {
        // Arrange
        var minTime = DateTimeOffset.MinValue;

        // Act
        var building = BuildingLocationDomainBuilder
            .Create()
            .SetUpdatedAt(minTime)
            .Build();

        // Assert
        building.UpdatedAt.ShouldBe(minTime);
    }

    [Fact]
    public void UpdatedAt_Should_AcceptMaxValue()
    {
        // Arrange
        var maxTime = DateTimeOffset.MaxValue;

        // Act
        var building = BuildingLocationDomainBuilder
            .Create()
            .SetUpdatedAt(maxTime)
            .Build();

        // Assert
        building.UpdatedAt.ShouldBe(maxTime);
    }

    [Fact]
    public void BuildingLocation_Should_BeValid_When_AllPropertiesAreValid()
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder.Create().Build();

        // Assert
        DomainTestHelpers.IsValidBuildingLocation(building).ShouldBeTrue();
    }

    [Fact]
    public void BuildingLocation_Should_AcceptEmptyString_When_EmptyNameProvided()
    {
        // Act
        var building = CreateBuilding(name: "");

        // Assert
        building.ShouldNotBeNull();
        building.Name.ShouldBe("");
    }

    [Theory]
    [InlineData("A")]
    [InlineData("Valid Building Name")]
    [InlineData("Building with numbers 123")]
    [InlineData("Building-with-hyphens")]
    [InlineData("Building_with_underscores")]
    public void Name_Should_AcceptValidStrings_When_NonEmptyStringProvided(string name)
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder
            .Create()
            .SetName(name)
            .Build();

        // Assert
        building.Name.ShouldBe(name);
    }

    [Theory]
    [InlineData("Office")]
    [InlineData("Residential")]
    [InlineData("Commercial")]
    [InlineData("Industrial")]
    public void Type_Should_AcceptValidTypes_When_ValidTypeProvided(string type)
    {
        // Arrange & Act
        var building = BuildingLocationDomainBuilder
            .Create()
            .SetType(type)
            .Build();

        // Assert
        building.Type.ShouldBe(type);
    }
}