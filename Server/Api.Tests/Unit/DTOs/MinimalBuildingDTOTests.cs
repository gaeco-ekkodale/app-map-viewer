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
using Gaeco.MapViewer.Api.Tests.Shared.Builders;
using static Gaeco.MapViewer.Api.Tests.Shared.Helpers.TestCoordinates;

namespace Gaeco.MapViewer.Api.Tests.Unit.DTOs;

/// <summary>
/// Unit tests for MinimalBuildingDTO to verify correct mapping from domain models and JSON serialization.
/// </summary>
public class MinimalBuildingDTOTests
{
    [Fact]
    public void FromDomain_ShouldMapAllProperties_WhenGivenValidBuildingLocation()
    {
        // Arrange
        var buildingId = Guid.NewGuid().ToString();
        var buildingLocation = TestBuildings.Create(buildingId, "Test Building", BerlinLat, BerlinLon);

        // Act
        var dto = MinimalBuildingDTO.FromDomain(
            new ReadableBuilding(buildingLocation, buildingLocation.Name, buildingLocation.Type, null, new HashSet<(string, string)>()));

        // Assert
        Assert.NotNull(dto);
        Assert.Equal(buildingId, dto.Id);
        Assert.Equal("Test Building", dto.Name);
        Assert.Equal(BerlinLat, dto.Latitude);
        Assert.Equal(BerlinLon, dto.Longitude);
        Assert.Equal("office", dto.Type);
    }
}
