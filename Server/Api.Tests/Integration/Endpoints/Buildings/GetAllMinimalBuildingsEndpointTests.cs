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


namespace Gaeco.MapViewer.Api.Tests.Integration.Endpoints.Buildings;

public class GetAllMinimalBuildingsEndpointTests : ApiTestBase
{
    public GetAllMinimalBuildingsEndpointTests(ApiWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Get_ShouldReturnOk_WhenBuildingsExist()
    {
        // Arrange
        var id1 = Guid.NewGuid().ToString();
        var id2 = Guid.NewGuid().ToString();
        var id3 = Guid.NewGuid().ToString();
        var id4 = Guid.NewGuid().ToString();

        SeedData(context =>
        {
            context.BuildingLocations.Add(TestBuildings.Create(id1, "Test Building 1", 0.0, 0.0));
            context.BuildingLocations.Add(TestBuildings.Create(id2, "Test Building 2", 1.0, 1.0, "residential"));
        });

        // Act
        var response = await Client.GetAsync("api/minimalbuildings", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var buildings = await Client.GetJsonAsync<IEnumerable<MinimalBuildingDTO>>("api/minimalbuildings");
        buildings.ShouldNotBeNull();

        var building1 = buildings.FirstOrDefault(b => b.Id == id1);
        var building2 = buildings.FirstOrDefault(b => b.Id == id2);

        buildings.Count().ShouldBe(2);

        building1.ShouldNotBeNull();
        building1.Id.ShouldBe(id1);
        building1.Name.ShouldBe("Test Building 1");
        building1.Latitude.ShouldBe(0.0);
        building1.Longitude.ShouldBe(0.0);
        building1.Type.ShouldBe("office");

        building2.ShouldNotBeNull();
        building2.Id.ShouldBe(id2);
        building2.Name.ShouldBe("Test Building 2");
        building2.Latitude.ShouldBe(1.0);
        building2.Longitude.ShouldBe(1.0);
        building2.Type.ShouldBe("residential");
    }

    [Fact]
    public async Task Get_ShouldReturnOk_WhenNoBuildingsExist()
    {
        // Arrange

        // Act
        var response = await Client.GetAsync("api/minimalbuildings", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var buildings = await Client.GetJsonAsync<IEnumerable<MinimalBuildingDTO>>("api/minimalbuildings");
        buildings.ShouldNotBeNull();
        buildings.ShouldBeEmpty();
    }

}