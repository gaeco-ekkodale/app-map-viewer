// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Infrastructure.Repositories;
using Gaeco.MapViewer.Infrastructure.Tests.Shared;
using Gaeco.MapViewer.Infrastructure.Tests.Shared.Builders;
using Shouldly;

namespace Gaeco.MapViewer.Infrastructure.Tests.Integration.Repositories;

/// <summary>A user sees the markers of the use cases in which one of the user's groups has a right on the building's classification.</summary>
public sealed class BuildingLocationRepositoryTests : TestContextBase
{
    private const string Building = "https://ibpdi.org/ontology/2.0/Building";
    private static readonly Guid UseCaseA = new("11111111-1111-1111-1111-111111111111");
    private static readonly Guid UseCaseB = new("22222222-2222-2222-2222-222222222222");
    private static readonly Guid Planners = new("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid Others = new("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private static readonly Guid[] Both = [UseCaseA, UseCaseB];

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetVisibleAsync_ShouldReturnOnlyTheUseCasesTheGroupsHaveARightIn()
    {
        using var context = CreateContext();
        context.BuildingLocations.AddRange(
            new BuildingLocationBuilder().WithId("in-a").WithUseCaseId(UseCaseA).Build(),
            new BuildingLocationBuilder().WithId("in-b").WithUseCaseId(UseCaseB).Build());
        context.AddRights(UseCaseA, Planners, Building);
        context.AddRights(UseCaseB, Others, Building);
        await context.SaveChangesAsync(Ct);

        var visible = await new BuildingLocationRepository(context).GetVisibleAsync(Both, [Planners], Ct);

        visible.Select(b => b.Id).ShouldBe(["in-a"]);
    }

    [Fact]
    public async Task GetVisibleAsync_ShouldReturnOnlyTheGivenUseCases()
    {
        using var context = CreateContext();
        context.BuildingLocations.AddRange(
            new BuildingLocationBuilder().WithId("in-a").WithUseCaseId(UseCaseA).Build(),
            new BuildingLocationBuilder().WithId("in-b").WithUseCaseId(UseCaseB).Build());
        context.AddRights(UseCaseA, Planners, Building);
        context.AddRights(UseCaseB, Planners, Building);
        await context.SaveChangesAsync(Ct);

        var visible = await new BuildingLocationRepository(context).GetVisibleAsync([UseCaseB], [Planners], Ct);

        visible.Select(b => b.Id).ShouldBe(["in-b"]);
    }

    [Fact]
    public async Task GetVisibleAsync_ShouldNeedARightOnTheBuildingsClassification()
    {
        using var context = CreateContext();
        context.BuildingLocations.Add(new BuildingLocationBuilder().WithId("in-a").WithUseCaseId(UseCaseA).Build());
        context.AddRights(UseCaseA, Planners, "https://ibpdi.org/ontology/2.0/Address");
        await context.SaveChangesAsync(Ct);

        (await new BuildingLocationRepository(context).GetVisibleAsync(Both, [Planners], Ct)).ShouldBeEmpty();
    }

    [Fact]
    public async Task GetVisibleAsync_ShouldReturnNothing_WithoutGroups()
    {
        using var context = CreateContext();
        context.BuildingLocations.Add(new BuildingLocationBuilder().WithUseCaseId(UseCaseA).Build());
        context.AddRights(UseCaseA, Planners, Building);
        await context.SaveChangesAsync(Ct);

        (await new BuildingLocationRepository(context).GetVisibleAsync(Both, [], Ct)).ShouldBeEmpty();
    }

    [Fact]
    public async Task GetVisibleAsync_ShouldReturnABuildingOfSeveralUseCasesOncePerUseCase_InUseCaseOrder()
    {
        using var context = CreateContext();
        context.BuildingLocations.AddRange(
            new BuildingLocationBuilder().WithId("shared").WithUseCaseId(UseCaseB).WithName("In B").Build(),
            new BuildingLocationBuilder().WithId("shared").WithUseCaseId(UseCaseA).WithName("In A").Build());
        context.AddRights(UseCaseA, Planners, Building);
        context.AddRights(UseCaseB, Planners, Building);
        await context.SaveChangesAsync(Ct);

        var visible = await new BuildingLocationRepository(context).GetVisibleAsync(Both, [Planners], Ct);

        visible.Select(b => b.Name).ShouldBe(["In A", "In B"]);
    }

    [Fact]
    public async Task GetVisibleInBoundsAsync_ShouldReturnOnlyTheBuildingsInsideTheBox()
    {
        using var context = CreateContext();
        context.BuildingLocations.AddRange(
            new BuildingLocationBuilder().WithId("berlin").WithUseCaseId(UseCaseA).WithCoordinates(52.52, 13.405).Build(),
            new BuildingLocationBuilder().WithId("paris").WithUseCaseId(UseCaseA).WithCoordinates(48.8584, 2.2945).Build());
        context.AddRights(UseCaseA, Planners, Building);
        await context.SaveChangesAsync(Ct);

        var visible = await new BuildingLocationRepository(context)
            .GetVisibleInBoundsAsync(Both, [Planners], north: 55, south: 50, west: 10, east: 15, Ct);

        visible.Select(b => b.Id).ShouldBe(["berlin"]);
    }

    [Fact]
    public async Task FindVisibleAsync_ShouldFindTheBuilding_ByItsOwnIdOrByItsAddress()
    {
        using var context = CreateContext();
        context.BuildingLocations.Add(
            new BuildingLocationBuilder().WithId("building").WithAddressId("address").WithUseCaseId(UseCaseA).Build());
        context.AddRights(UseCaseA, Planners, Building);
        await context.SaveChangesAsync(Ct);
        var repository = new BuildingLocationRepository(context);

        (await repository.FindVisibleAsync(Both, [Planners], "building", Ct)).ShouldHaveSingleItem().Id.ShouldBe("building");
        (await repository.FindVisibleAsync(Both, [Planners], "address", Ct)).ShouldHaveSingleItem().Id.ShouldBe("building");
        (await repository.FindVisibleAsync(Both, [Others], "building", Ct)).ShouldBeEmpty();
    }
}
