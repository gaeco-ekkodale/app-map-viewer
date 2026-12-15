// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.Services;
using Gaeco.MapViewer.Api.Tests.Shared.Builders;
using Gaeco.MapViewer.Api.Tests.Shared.Fixtures;
using Gaeco.MapViewer.Domain.Models;
using Gaeco.MapViewer.Domain.Repositories;
using Gaeco.Access.Projection;
using NSubstitute;
using Shouldly;
using static Gaeco.MapViewer.Api.Tests.Shared.Helpers.TestCoordinates;

namespace Gaeco.MapViewer.Api.Tests.Unit.Services;

public class VisibleBuildingsTests
{
    private static readonly Guid Group = new("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid OtherUseCase = new("ffffffff-ffff-ffff-ffff-ffffffffffff");

    private readonly IBuildingLocationRepository _repository = Substitute.For<IBuildingLocationRepository>();
    private readonly IAccessCatalog _access = Substitute.For<IAccessCatalog>();
    private readonly FakeGraphProjectionProgress _progress = new(TestBuildings.UseCaseId, OtherUseCase);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private VisibleBuildings Buildings(params BuildingLocation[] markers)
    {
        _repository.GetVisibleAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(call => markers.Where(m => call.ArgAt<IReadOnlyCollection<Guid>>(0).Contains(m.UseCaseId)).ToList());
        var groups = Substitute.For<ICurrentUserGroups>();
        groups.GetAsync(Arg.Any<CancellationToken>()).Returns([Group]);
        return new VisibleBuildings(_repository, _access, groups, _progress);
    }

    private void Grant(Guid useCaseId, params string[] withoutProperties) =>
        _access.GetEffectiveRightsAsync(useCaseId, Arg.Any<IEnumerable<Guid>>(), Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns([.. TestBuildings.MarkerRights.Where(r => !withoutProperties.Contains(r.PropertyIdentifier))]);

    [Fact]
    public async Task AMarkerWhoseCoordinatesTheUserMayNotRead_ShouldBeLeftOut()
    {
        var buildings = Buildings(TestBuildings.Create("tower", "Eiffel Tower", EiffelTowerLat, EiffelTowerLon));
        Grant(TestBuildings.UseCaseId, TestBuildings.Latitude);

        (await buildings.GetAsync(Ct)).ShouldBeEmpty();
    }

    [Fact]
    public async Task ABuildingOfSeveralUseCases_ShouldComeFromTheFirstWhoseCoordinatesTheUserMayRead()
    {
        var hidden = TestBuildings.Create("tower", "Hidden", EiffelTowerLat, EiffelTowerLon);
        var shown = TestBuildings.Create("tower", "Shown", EiffelTowerLat, EiffelTowerLon);
        var buildings = Buildings(hidden, new BuildingLocation
        {
            UseCaseId = OtherUseCase, Id = shown.Id, ClassificationIdentifier = shown.ClassificationIdentifier,
            Name = shown.Name, Latitude = shown.Latitude, Longitude = shown.Longitude, Type = shown.Type,
            AddressId = shown.AddressId, AddressClassificationIdentifier = shown.AddressClassificationIdentifier,
            NameProperty = shown.NameProperty, LatitudeProperty = shown.LatitudeProperty,
            LongitudeProperty = shown.LongitudeProperty, UpdatedAt = shown.UpdatedAt,
        });
        Grant(TestBuildings.UseCaseId, TestBuildings.Longitude);
        Grant(OtherUseCase);

        var building = (await buildings.GetAsync(Ct)).ShouldHaveSingleItem();

        building.Marker.UseCaseId.ShouldBe(OtherUseCase);
        building.Name.ShouldBe("Shown");
    }

    [Fact]
    public async Task AMarkerOfAHiddenUseCase_ShouldBeLeftOut()
    {
        var buildings = Buildings(TestBuildings.Create("tower", "Eiffel Tower", EiffelTowerLat, EiffelTowerLon));
        Grant(TestBuildings.UseCaseId);
        _progress.Show(OtherUseCase);

        (await buildings.GetAsync(Ct)).ShouldBeEmpty();
    }

    [Fact]
    public async Task NameTypeAndDescription_ShouldBeLeftOut_WithoutARightOnTheirProperties()
    {
        var buildings = Buildings(TestBuildings.Create("tower", "Eiffel Tower", EiffelTowerLat, EiffelTowerLon, description: "Iron"));
        Grant(TestBuildings.UseCaseId, TestBuildings.Name, TestBuildings.Type, TestBuildings.Description);

        var building = (await buildings.GetAsync(Ct)).ShouldHaveSingleItem();

        building.Name.ShouldBeNull();
        building.Type.ShouldBeNull();
        building.Description.ShouldBeNull();
    }

    [Fact]
    public async Task NameTypeAndDescription_ShouldBeShown_WithARightOnTheirProperties()
    {
        var buildings = Buildings(TestBuildings.Create("tower", "Eiffel Tower", EiffelTowerLat, EiffelTowerLon, description: "Iron"));
        Grant(TestBuildings.UseCaseId);

        var building = (await buildings.GetAsync(Ct)).ShouldHaveSingleItem();

        building.Name.ShouldBe("Eiffel Tower");
        building.Type.ShouldBe("office");
        building.Description.ShouldBe("Iron");
    }

    [Fact]
    public async Task ANameReadFromTheAddress_ShouldNeedARightOnTheAddressProperty()
    {
        var marker = TestBuildings.Create("tower", "Champ de Mars 5", EiffelTowerLat, EiffelTowerLon);
        marker.NameProperty = "https://ibpdi.org/ontology/2.0/Address/Name";
        marker.NameFromAddress = true;
        var buildings = Buildings(marker);
        Grant(TestBuildings.UseCaseId);

        (await buildings.GetAsync(Ct)).ShouldHaveSingleItem().Name.ShouldBeNull();
    }
}
