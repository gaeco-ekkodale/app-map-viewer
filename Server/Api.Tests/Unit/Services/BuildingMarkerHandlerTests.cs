// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.Options;
using Gaeco.MapViewer.Api.Services;
using Gaeco.MapViewer.Api.Tests.Shared.Builders;
using Gaeco.MapViewer.Api.Utilities;
using Gaeco.Graph.Contracts;
using Gaeco.Graph.Projection;
using Gaeco.Graph.Projection.Entities;
using Gaeco.MapViewer.Infrastructure;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shouldly;

namespace Gaeco.MapViewer.Api.Tests.Unit.Services;

/// <summary>
/// The markers follow the graph projection: a building with an address that has coordinates gets one,
/// and loses it when the address, the relation or the building goes.
/// </summary>
public class BuildingMarkerHandlerTests : IDisposable
{
    private const string HasBuilding = "https://ibpdi.org/ontology/2.0/addressHasBuilding";
    private static readonly Guid UseCase = TestBuildings.UseCaseId;

    private readonly MapServiceDbContext _db = new(new DbContextOptionsBuilder<MapServiceDbContext>()
        .UseInMemoryDatabase($"markers-{Guid.NewGuid():N}").Options);

    private readonly IBuildingChangeNotifier _changes = Substitute.For<IBuildingChangeNotifier>();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private BuildingMarkerHandler Handler() => new(
        _db,
        new TestGraphQueries(_db),
        _changes,
        Microsoft.Extensions.Options.Options.Create(new GuidelineOptions
        {
            Classifications = new GuidelineClassificationsOptions
            {
                Building = new ClassificationOptions
                {
                    ClassType = TestBuildings.BuildingClass,
                    Properties = new() { ["Name"] = ["Name"], ["Type"] = ["Primary_type"], ["Description"] = ["Description"] },
                },
                Address = new ClassificationOptions
                {
                    ClassType = TestBuildings.AddressClass,
                    Properties = new() { ["Latitude"] = ["Latitude"], ["Longitude"] = ["Longitude"] },
                },
            },
        }),
        Microsoft.Extensions.Options.Options.Create(new RelationsOptions { ["Address-Building"] = HasBuilding }));

    private async Task SeedTowerAsync(string latitude = "48.8584", string status = NodeStatus.Active)
    {
        _db.AddNode(UseCase, "building", TestBuildings.BuildingClass,
            new() { ["https://ibpdi.org/ontology/2.0/Building/Name"] = "Eiffel Tower", ["Primary_type"] = "tower" }, status);
        _db.AddNode(UseCase, "address", TestBuildings.AddressClass,
            new() { ["Latitude"] = latitude, ["Longitude"] = "2.2945" });
        _db.AddRelation(UseCase, "address", HasBuilding, "building");
        await _db.SaveChangesAsync(Ct);
    }

    private async Task ApplyAsync(GraphChanges changes)
    {
        await Handler().OnBatchAppliedAsync(changes, Ct);
        await _db.SaveChangesAsync(Ct);
        _db.ChangeTracker.Clear();
    }

    private static GraphChanges Upserted(params string[] nodeIds) => new()
    {
        UseCaseId = UseCase,
        UpsertedNodes = [.. nodeIds.Select(id => new NodeUpsertedChange { NodeId = id, IsNew = true })],
    };

    [Fact]
    public async Task ABuildingWithAnAddressWithCoordinates_ShouldGetAMarker()
    {
        await SeedTowerAsync();

        await ApplyAsync(Upserted("building", "address"));

        var marker = await _db.BuildingLocations.SingleAsync(Ct);
        marker.UseCaseId.ShouldBe(UseCase);
        marker.Id.ShouldBe("building");
        marker.AddressId.ShouldBe("address");
        marker.Name.ShouldBe("Eiffel Tower");
        marker.Type.ShouldBe("tower");
        marker.Latitude.ShouldBe(48.8584);
        marker.Longitude.ShouldBe(2.2945);
        marker.NameProperty.ShouldBe("https://ibpdi.org/ontology/2.0/Building/Name");
        marker.NameFromAddress.ShouldBeFalse();
        marker.TypeProperty.ShouldBe("Primary_type");
        marker.DescriptionProperty.ShouldBeNull();
        marker.LatitudeProperty.ShouldBe("Latitude");
        marker.LongitudeProperty.ShouldBe("Longitude");
        _changes.Received().NotifyChanged(UseCase.ToString());
    }

    [Fact]
    public async Task AnAddressWithoutValidCoordinates_ShouldPlaceNothing()
    {
        await SeedTowerAsync(latitude: "north");

        await ApplyAsync(Upserted("building", "address"));

        (await _db.BuildingLocations.AnyAsync(Ct)).ShouldBeFalse();
    }

    [Fact]
    public async Task AnArchivedBuilding_ShouldLoseItsMarker()
    {
        await SeedTowerAsync();
        await ApplyAsync(Upserted("building", "address"));

        var building = await _db.Set<ProjectedNode>().SingleAsync(n => n.NodeId == "building", Ct);
        _db.Remove(building);
        await _db.SaveChangesAsync(Ct);
        _db.AddNode(UseCase, "building", TestBuildings.BuildingClass, new() { ["Name"] = "Eiffel Tower" }, NodeStatus.Archived);
        await _db.SaveChangesAsync(Ct);
        _db.ChangeTracker.Clear();

        await ApplyAsync(Upserted("building"));

        (await _db.BuildingLocations.AnyAsync(Ct)).ShouldBeFalse();
    }

    [Fact]
    public async Task ADeletedAddress_ShouldTakeTheMarkerOfItsBuilding()
    {
        await SeedTowerAsync();
        await ApplyAsync(Upserted("building", "address"));

        // The tombstones of the address and its relation.
        _db.RemoveRange(_db.Set<ProjectedNode>().Where(n => n.NodeId == "address"));
        _db.RemoveRange(_db.Set<ProjectedRelation>());
        await _db.SaveChangesAsync(Ct);
        _db.ChangeTracker.Clear();

        await ApplyAsync(new GraphChanges
        {
            UseCaseId = UseCase,
            DeletedNodes = [new NodeDeletedChange { NodeId = "address" }],
        });

        (await _db.BuildingLocations.AnyAsync(Ct)).ShouldBeFalse();
    }

    [Fact]
    public async Task ARelationArrivingAfterItsEnds_ShouldPlaceTheBuilding()
    {
        await SeedTowerAsync();

        await ApplyAsync(new GraphChanges
        {
            UseCaseId = UseCase,
            UpsertedRelations = [new RelationUpsertedChange { Subject = "address", Predicate = HasBuilding, Object = "building", IsNew = true }],
        });

        (await _db.BuildingLocations.SingleAsync(Ct)).Id.ShouldBe("building");
    }

    [Fact]
    public async Task AChangeThatLeavesTheMarkerAsItWas_ShouldNotAnnounceAnything()
    {
        await SeedTowerAsync();
        await ApplyAsync(Upserted("building", "address"));
        _changes.ClearReceivedCalls();

        await ApplyAsync(Upserted("building"));

        _changes.DidNotReceiveWithAnyArgs().NotifyChanged(default);
    }

    public void Dispose() => _db.Dispose();

    /// <summary>The queries of the package over the test's context.</summary>
    private sealed class TestGraphQueries(MapServiceDbContext db) : IGraphQueries
    {
        public IQueryable<ProjectedNode> Nodes => db.Set<ProjectedNode>().AsNoTracking();

        public IQueryable<ProjectedRelation> Relations => db.Set<ProjectedRelation>().AsNoTracking();

        public IQueryable<ProjectedRelation> VisibleRelations => Relations.Where(r =>
            Nodes.Any(n => n.UseCaseId == r.UseCaseId && n.NodeId == r.Subject && n.Status == NodeStatus.Active)
            && Nodes.Any(n => n.UseCaseId == r.UseCaseId && n.NodeId == r.Object && n.Status == NodeStatus.Active));

        public IQueryable<ProjectedBatch> Batches => db.Set<ProjectedBatch>().AsNoTracking();
    }
}
