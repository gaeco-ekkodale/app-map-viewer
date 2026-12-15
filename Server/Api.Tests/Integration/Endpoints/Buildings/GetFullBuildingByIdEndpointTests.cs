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
using Gaeco.Access.Projection;
using NSubstitute;
using System.Net;
using Shouldly;
using static Gaeco.MapViewer.Api.Tests.Shared.Helpers.TestCoordinates;

namespace Gaeco.MapViewer.Api.Tests.Integration.Endpoints.Buildings;

public class GetFullBuildingByIdEndpointTests : ApiTestBase
{
    private const string KnownTestId = "building-1";
    private const string AddressId = "address-of-building-1";
    private const string City = "https://ibpdi.org/ontology/2.0/Address/City";
    private const string Country = "https://ibpdi.org/ontology/2.0/Country";
    private const string Secret = "https://ibpdi.org/ontology/2.0/Building/Secret";

    public GetFullBuildingByIdEndpointTests(ApiWebApplicationFactory factory) : base(factory)
    {
        // The user may read what the marker shows, City and Country, not Secret.
        Factory.AccessCatalog
            .GetEffectiveRightsAsync(Arg.Any<Guid>(), Arg.Any<IEnumerable<Guid>>(), Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns(
            [
                .. TestBuildings.MarkerRights,
                new ClassificationPropertyRight(TestBuildings.AddressClass, City, "Read"),
                new ClassificationPropertyRight(TestBuildings.BuildingClass, Country, "Read"),
            ]);
    }

    private void SeedEiffelTower() => SeedData(context =>
    {
        context.BuildingLocations.Add(TestBuildings.Create(
            KnownTestId, "Eiffel Tower", EiffelTowerLat, EiffelTowerLon,
            description: "An iron lattice tower on the Champ de Mars."));
        context.AddNode(TestBuildings.UseCaseId, KnownTestId, TestBuildings.BuildingClass,
            new() { [Country] = "France", [Secret] = "hidden" });
        context.AddNode(TestBuildings.UseCaseId, AddressId, TestBuildings.AddressClass,
            new() { [City] = "Paris" });
    });

    [Fact]
    public async Task Get_ShouldReturnTheBuilding()
    {
        SeedEiffelTower();

        var building = await Client.GetJsonAsync<FullBuildingDTO>($"api/fullbuilding/{KnownTestId}");

        building.ShouldNotBeNull();
        building.Id.ShouldBe(KnownTestId);
        building.UseCaseId.ShouldBe(TestBuildings.UseCaseId);
        building.Name.ShouldBe("Eiffel Tower");
        building.Latitude.ShouldBe(EiffelTowerLat);
        building.Longitude.ShouldBe(EiffelTowerLon);
        building.Type.ShouldBe("office");
        building.Description.ShouldBe("An iron lattice tower on the Champ de Mars.");
        building.AddressId.ShouldBe(AddressId);
    }

    [Fact]
    public async Task Get_ShouldShowOnlyTheValuesTheUserMayRead_LabelledByTheirLastSegment()
    {
        SeedEiffelTower();

        var building = await Client.GetJsonAsync<FullBuildingDTO>($"api/fullbuilding/{KnownTestId}");

        building.ShouldNotBeNull();
        building.Metadata["City"]?.ToString().ShouldBe("Paris");
        building.Metadata["Country"]?.ToString().ShouldBe("France");
        building.Metadata.Keys.ShouldNotContain("Secret");
        building.Metadata.Keys.ShouldNotContain(key => key.StartsWith("https://", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Get_ShouldReturnNotFound_WithoutARightOnTheCoordinates()
    {
        SeedEiffelTower();
        Factory.AccessCatalog
            .GetEffectiveRightsAsync(Arg.Any<Guid>(), Arg.Any<IEnumerable<Guid>>(), Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns([.. TestBuildings.MarkerRights.Where(r => r.PropertyIdentifier != TestBuildings.Longitude)]);

        var response = await Client.GetAsync($"api/fullbuilding/{KnownTestId}", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Get_ShouldReturnNotFound_WhenTheUseCaseIsHidden()
    {
        SeedEiffelTower();
        Factory.GraphProgress.Show();

        var response = await Client.GetAsync($"api/fullbuilding/{KnownTestId}", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Get_ShouldFindTheBuilding_ByItsAddress()
    {
        SeedEiffelTower();

        var building = await Client.GetJsonAsync<FullBuildingDTO>($"api/fullbuilding/{AddressId}");

        building.ShouldNotBeNull();
        building.Id.ShouldBe(KnownTestId);
    }

    [Fact]
    public async Task Get_ShouldReturnNotFound_WhenBuildingDoesNotExist()
    {
        var response = await Client.GetAsync("api/fullbuilding/unknown", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Get_ShouldReturnNotFound_WhenTheUserMayNotSeeTheUseCase()
    {
        var otherUseCase = Guid.NewGuid();
        SeedData(context => context.BuildingLocations.Add(new Domain.Models.BuildingLocation
        {
            UseCaseId = otherUseCase,
            Id = "elsewhere",
            ClassificationIdentifier = TestBuildings.BuildingClass,
            Name = "Elsewhere",
            Latitude = BerlinLat,
            Longitude = BerlinLon,
            Type = "office",
            AddressId = "address-elsewhere",
            AddressClassificationIdentifier = TestBuildings.AddressClass,
            LatitudeProperty = TestBuildings.Latitude,
            LongitudeProperty = TestBuildings.Longitude,
            UpdatedAt = DateTimeOffset.UtcNow,
        }));

        var response = await Client.GetAsync("api/fullbuilding/elsewhere", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
