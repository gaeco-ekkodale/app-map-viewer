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
using System.Net;
using Shouldly;
using static Gaeco.MapViewer.Api.Tests.Shared.Helpers.TestCoordinates;

namespace Gaeco.MapViewer.Api.Tests.Integration.Endpoints.Buildings;

public class GetPortfolioBuildingsEndpointTests(ApiWebApplicationFactory factory) : ApiTestBase(factory)
{
    private const string PortfolioClass = "https://ibpdi.org/ontology/2.0/Portfolio";
    private const string HasBuilding = "https://ibpdi.org/ontology/2.0/portfolioHasBuilding";
    private const string PortfolioId = "portfolio-1";

    /// <summary>A portfolio with a placed building, one without coordinates and one outside the portfolio.</summary>
    private void SeedPortfolio(bool portfolioRight = true) => SeedData(context =>
    {
        if (portfolioRight)
            context.AddRights(TestBuildings.UseCaseId, ApiWebApplicationFactory.TestGroup, PortfolioClass);
        context.AddNode(TestBuildings.UseCaseId, PortfolioId, PortfolioClass, new() { ["Name"] = "Demo" });

        context.BuildingLocations.Add(TestBuildings.Create("berlin", "Berlin", BerlinLat, BerlinLon));
        context.AddNode(TestBuildings.UseCaseId, "berlin", TestBuildings.BuildingClass, new() { [TestBuildings.Name] = "Berlin" });
        context.AddRelation(TestBuildings.UseCaseId, PortfolioId, HasBuilding, "berlin");

        context.AddNode(TestBuildings.UseCaseId, "nowhere", TestBuildings.BuildingClass, new() { [TestBuildings.Name] = "Nowhere" });
        context.AddRelation(TestBuildings.UseCaseId, PortfolioId, HasBuilding, "nowhere");

        context.BuildingLocations.Add(TestBuildings.Create("paris", "Paris", EiffelTowerLat, EiffelTowerLon));
        context.AddNode(TestBuildings.UseCaseId, "paris", TestBuildings.BuildingClass, new() { [TestBuildings.Name] = "Paris" });
    });

    [Fact]
    public async Task Get_ShouldReturnTheMarkers_AndTheBuildingsWithoutCoordinates()
    {
        SeedPortfolio();

        var result = await Client.GetJsonAsync<PortfolioBuildingsDTO>($"api/portfoliobuildings/{PortfolioId}");

        result.ShouldNotBeNull();
        result.Markers.Select(m => m.Id).ShouldBe(["berlin"]);
        result.Markers[0].Latitude.ShouldBe(BerlinLat);
        result.Unplaced.Select(b => (b.Id, b.Name)).ShouldBe([("nowhere", "Nowhere")]);
    }

    [Fact]
    public async Task Get_ShouldReturnNotFound_WithoutARightOnThePortfolio()
    {
        SeedPortfolio(portfolioRight: false);

        var response = await Client.GetAsync($"api/portfoliobuildings/{PortfolioId}", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Get_ShouldReturnNotFound_ForANodeThatIsNoPortfolio()
    {
        SeedPortfolio();

        var response = await Client.GetAsync("api/portfoliobuildings/berlin", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
