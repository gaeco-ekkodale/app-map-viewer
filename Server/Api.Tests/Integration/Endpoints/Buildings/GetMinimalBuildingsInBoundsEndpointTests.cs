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
using Gaeco.MapViewer.Api.Tests.Shared.Base;
using Gaeco.MapViewer.Api.Tests.Shared.Builders;
using Gaeco.MapViewer.Api.Tests.Shared.Fixtures;
using Gaeco.MapViewer.Api.Tests.Shared.Helpers;
using Gaeco.MapViewer.Domain.Models;
using System.Net;
using Shouldly;
using static Gaeco.MapViewer.Api.Tests.Shared.Helpers.TestCoordinates;

namespace Gaeco.MapViewer.Api.Tests.Integration.Endpoints.Buildings;

public class GetMinimalBuildingsInBoundsEndpointTests : ApiTestBase
{
    private const string DefaultBoundsQuery = "api/minimalbuildings/bounds?north=52.6&south=52.4&west=13.3&east=13.5";

    public GetMinimalBuildingsInBoundsEndpointTests(ApiWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Get_ShouldReturnOk_WhenValidBoundsProvided()
    {
        // Arrange
        SeedData(context =>
        {
            context.BuildingLocations.Add(TestBuildings.Create(Guid.NewGuid().ToString(), "Building Inside", BerlinLat, BerlinLon));
            
            context.BuildingLocations.Add(TestBuildings.Create(Guid.NewGuid().ToString(), "Building Outside", 53.0000, 14.0000, "residential"));
        });

        // Act
        var response = await Client.GetAsync(DefaultBoundsQuery, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var buildings = await Client.GetJsonAsync<IEnumerable<MinimalBuildingDTO>>(DefaultBoundsQuery);
        buildings.ShouldNotBeNull();
        buildings.Count().ShouldBe(1);
        buildings.First().Name.ShouldBe("Building Inside");
    }

    [Fact]
    public async Task Get_ShouldReturnEmptyArray_WhenNoBuildingsInBounds()
    {
        // Arrange
        SeedData(context =>
        {
            context.BuildingLocations.Add(TestBuildings.Create(Guid.NewGuid().ToString(), "Building Outside", 53.0000, 14.0000));
        });

        // Act
        var response = await Client.GetAsync(DefaultBoundsQuery, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var buildings = await Client.GetJsonAsync<IEnumerable<MinimalBuildingDTO>>(DefaultBoundsQuery);
        buildings.ShouldNotBeNull();
        buildings.ShouldBeEmpty();
    }

    [Fact]
    public async Task Get_ShouldReturnBadRequest_WhenInvalidBoundsProvided()
    {
        // Arrange & Act
        var response = await Client.GetAsync("api/minimalbuildings/bounds?north=invalid&south=52.4&west=13.3&east=13.5", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_ShouldReturnBadRequest_WhenMissingAllQueryParameters()
    {
        // Arrange & Act
        var response = await Client.GetAsync("api/minimalbuildings/bounds", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_ShouldReturnBadRequest_WhenMissingPartialQueryParameters()
    {
        // Arrange & Act
        var response = await Client.GetAsync("api/minimalbuildings/bounds?south=52.4&west=13.3&east=13.5", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_ShouldHandleEdgeCaseBounds_WhenValidCoordinates()
    {
        // Arrange
        SeedData(context =>
        {
            context.BuildingLocations.Add(TestBuildings.Create(Guid.NewGuid().ToString(), "Edge Building", 0.0, 0.0));
        });

        // Act
        var response = await Client.GetAsync("api/minimalbuildings/bounds?north=1&south=-1&west=-1&east=1", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var buildings = await Client.GetJsonAsync<IEnumerable<MinimalBuildingDTO>>("api/minimalbuildings/bounds?north=1&south=-1&west=-1&east=1");
        buildings.ShouldNotBeNull();
        buildings.Count().ShouldBe(1);
        buildings.First().Name.ShouldBe("Edge Building");
    }
}