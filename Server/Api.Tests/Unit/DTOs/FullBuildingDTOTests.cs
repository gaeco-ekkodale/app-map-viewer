// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.DTOs;
using Gaeco.MapViewer.Api.Services;
using Gaeco.MapViewer.Domain.Models;
using Gaeco.MapViewer.Api.Tests.Shared.Builders;
using static Gaeco.MapViewer.Api.Tests.Shared.Helpers.TestCoordinates;

namespace Gaeco.MapViewer.Api.Tests.Unit.DTOs;

public class FullBuildingDTOTests
{
    private static ReadableBuilding Readable(BuildingLocation marker) =>
        new(marker, marker.Name, marker.Type, marker.Description, new HashSet<(string, string)>());

    [Fact]
    public void FromDomain_ShouldMapAllProperties_WhenGivenValidBuildingLocation()
    {
        // Arrange
        var buildingId = Guid.NewGuid().ToString();
        var buildingLocation = TestBuildings.Create(
            buildingId,
            "Full Test Building",
            BerlinLat,
            BerlinLon,
            description: "A building with a description");

        var metadata = new Dictionary<string, object?> { ["City"] = "Berlin" };

        // Act
        var dto = FullBuildingDTO.FromDomain(Readable(buildingLocation), metadata);

        // Assert
        Assert.NotNull(dto);
        Assert.Equal(buildingId, dto.Id);
        Assert.Equal("Full Test Building", dto.Name);
        Assert.Equal(BerlinLat, dto.Latitude);
        Assert.Equal(BerlinLon, dto.Longitude);
        Assert.Equal("office", dto.Type);
        Assert.Equal("A building with a description", dto.Description);
        Assert.Equal(metadata, dto.Metadata);
    }

    [Fact]
    public void FromDomain_ShouldCarryTheDescriptionFromTheProjection_NotAnEmptyPlaceholder()
    {
        // The description used to come back empty because it was fetched from the InstanceService
        // and never filled in here. It is part of the projected row now.
        // Arrange
        var buildingLocation = TestBuildings.Create(
            Guid.NewGuid().ToString(), "Described", BerlinLat, BerlinLon, description: "From the import");

        // Act
        var dto = FullBuildingDTO.FromDomain(Readable(buildingLocation), []);

        // Assert
        Assert.Equal("From the import", dto.Description);
    }
}
