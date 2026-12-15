// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.Helpers;
using Gaeco.MapViewer.Api.Options;
using Gaeco.MapViewer.Api.Utilities;
using Gaeco.MapViewer.Domain.Models;
using Gaeco.Graph.Contracts;
using Gaeco.Graph.Projection;
using Gaeco.Graph.Projection.Entities;
using Gaeco.MapViewer.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Gaeco.MapViewer.Api.Services;

/// <summary>
/// Keeps the markers in step with the graph projection: per applied batch, in its transaction, it
/// derives the marker of every building the batch touched from the projection as the batch leaves it.
/// </summary>
/// <remarks>
/// A building gets a marker while it is active and an active address with valid coordinates is
/// related to it by one of the configured predicates, in either direction. With several such
/// addresses the first by node id places it, so a rebuild picks the same one again.
/// </remarks>
public sealed class BuildingMarkerHandler(
    MapServiceDbContext db,
    IGraphQueries graph,
    IBuildingChangeNotifier changes,
    IOptions<GuidelineOptions> guidelineOptions,
    IOptions<RelationsOptions> relationsOptions) : IGraphProjectionHandler
{
    /// <summary>The marker type used when nothing supplied one.</summary>
    private const string DefaultType = "default";

    /// <summary>Used when neither the building nor its address has a name.</summary>
    private const string UnnamedBuilding = "Unnamed Building";

    /// <summary>How many node ids go into one query.</summary>
    private const int Chunk = 1000;

    private ClassificationOptions Building => guidelineOptions.Value.Classifications.Building;

    private ClassificationOptions Address => guidelineOptions.Value.Classifications.Address;

    /// <inheritdoc />
    public async Task OnBatchAppliedAsync(GraphChanges batch, CancellationToken cancellationToken)
    {
        var connectors = relationsOptions.Value.Values.Distinct(StringComparer.Ordinal).ToList();

        var touched = new HashSet<string>(StringComparer.Ordinal);
        touched.UnionWith(batch.UpsertedNodes.Select(c => c.NodeId));
        touched.UnionWith(batch.DeletedNodes.Select(c => c.NodeId));
        foreach (var relation in batch.UpsertedRelations.Where(r => connectors.Contains(r.Predicate)))
            touched.UnionWith([relation.Subject, relation.Object]);
        foreach (var relation in batch.DeletedRelations.Where(r => connectors.Contains(r.Predicate)))
            touched.UnionWith([relation.Subject, relation.Object]);

        var changed = false;
        foreach (var ids in touched.Chunk(Chunk))
        {
            var candidates = await BuildingsAround(batch.UseCaseId, ids, connectors, cancellationToken);
            foreach (var chunk in candidates.Chunk(Chunk))
                changed |= await Rederive(batch.UseCaseId, chunk, connectors, cancellationToken);
        }

        if (changed)
            changes.NotifyChanged(batch.UseCaseId.ToString());
    }

    /// <summary>
    /// The nodes themselves, the nodes related to them by a connector, and the buildings an address
    /// among them placed so far (its relations may be gone already).
    /// </summary>
    private async Task<HashSet<string>> BuildingsAround(
        Guid useCaseId, string[] ids, List<string> connectors, CancellationToken cancellationToken)
    {
        var candidates = new HashSet<string>(ids, StringComparer.Ordinal);

        var related = await graph.Relations
            .Where(r => r.UseCaseId == useCaseId && connectors.Contains(r.Predicate)
                        && (ids.Contains(r.Subject) || ids.Contains(r.Object)))
            .Select(r => new { r.Subject, r.Object })
            .ToListAsync(cancellationToken);
        foreach (var relation in related)
            candidates.UnionWith([relation.Subject, relation.Object]);

        candidates.UnionWith(await db.BuildingLocations
            .Where(b => b.UseCaseId == useCaseId && ids.Contains(b.AddressId))
            .Select(b => b.Id)
            .ToListAsync(cancellationToken));

        return candidates;
    }

    /// <summary>Writes or removes the marker of every candidate; true if any marker changed.</summary>
    private async Task<bool> Rederive(
        Guid useCaseId, string[] ids, List<string> connectors, CancellationToken cancellationToken)
    {
        var buildings = await graph.Nodes
            .Where(n => n.UseCaseId == useCaseId && ids.Contains(n.NodeId)
                        && n.Classification == Building.ClassType && n.Status == NodeStatus.Active)
            .ToListAsync(cancellationToken);
        var buildingIds = buildings.Select(b => b.NodeId).ToList();

        // Only relations whose two ends exist and are active.
        var relations = await graph.VisibleRelations
            .Where(r => r.UseCaseId == useCaseId && connectors.Contains(r.Predicate)
                        && (buildingIds.Contains(r.Subject) || buildingIds.Contains(r.Object)))
            .Select(r => new { r.Subject, r.Object })
            .ToListAsync(cancellationToken);
        var neighbourIds = relations.SelectMany(r => new[] { r.Subject, r.Object }).Distinct().ToList();

        var addresses = (await graph.Nodes
                .Where(n => n.UseCaseId == useCaseId && neighbourIds.Contains(n.NodeId)
                            && n.Classification == Address.ClassType)
                .ToListAsync(cancellationToken))
            .ToDictionary(n => n.NodeId, StringComparer.Ordinal);

        var stored = (await db.BuildingLocations
                .Where(b => b.UseCaseId == useCaseId && ids.Contains(b.Id))
                .ToListAsync(cancellationToken))
            .ToDictionary(b => b.Id, StringComparer.Ordinal);

        var changed = false;
        var placed = new HashSet<string>(StringComparer.Ordinal);
        foreach (var building in buildings)
        {
            var placing = relations
                .Where(r => r.Subject == building.NodeId || r.Object == building.NodeId)
                .Select(r => r.Subject == building.NodeId ? r.Object : r.Subject)
                .Distinct()
                .Order(StringComparer.Ordinal)
                .Select(id => addresses.GetValueOrDefault(id))
                .OfType<ProjectedNode>()
                .Select(address => new PlacingAddress(address, NodeValues.Of(address.Values)))
                .Select(address => address with { Coordinates = Coordinates(address.Values) })
                .FirstOrDefault(address => address.Coordinates.Length == 2);

            if (placing is null)
                continue;

            placed.Add(building.NodeId);
            changed |= Write(useCaseId, building, placing, stored.GetValueOrDefault(building.NodeId));
        }

        foreach (var (id, marker) in stored)
        {
            if (placed.Contains(id))
                continue;
            db.BuildingLocations.Remove(marker);
            changed = true;
        }

        return changed;
    }

    /// <summary>Adds or updates the marker; true if it changed. The projection saves the context with the batch.</summary>
    private bool Write(Guid useCaseId, ProjectedNode building, PlacingAddress address, BuildingLocation? marker)
    {
        var values = NodeValues.Of(building.Values);

        var buildingName = NodePropertyDecoder.FindFirst(values, Candidates(Building, "Name"));
        var name = buildingName ?? NodePropertyDecoder.FindFirst(address.Values, Candidates(Address, "Name"));
        var type = NodePropertyDecoder.FindFirst(values, Candidates(Building, "Type"));
        var description = NodePropertyDecoder.FindFirst(values, Candidates(Building, "Description"));

        // Imported values are cut to the column rather than failing every write for this building.
        var derived = new BuildingLocation
        {
            UseCaseId = useCaseId,
            Id = building.NodeId,
            ClassificationIdentifier = building.Classification,
            Name = Truncate(name?.Value ?? UnnamedBuilding),
            Latitude = address.Coordinates[0],
            Longitude = address.Coordinates[1],
            Type = Truncate(type?.Value ?? DefaultType),
            Description = description?.Value ?? string.Empty,
            AddressId = address.Node.NodeId,
            AddressClassificationIdentifier = address.Node.Classification,
            NameProperty = name?.Identifier,
            NameFromAddress = buildingName is null && name is not null,
            TypeProperty = type?.Identifier,
            DescriptionProperty = description?.Identifier,
            LatitudeProperty = NodePropertyDecoder.FindFirst(address.Values, Candidates(Address, "Latitude"))!.Value.Identifier,
            LongitudeProperty = NodePropertyDecoder.FindFirst(address.Values, Candidates(Address, "Longitude"))!.Value.Identifier,
            UpdatedAt = DateTimeOffset.UtcNow,
        };

        if (marker is null)
        {
            db.BuildingLocations.Add(derived);
            return true;
        }

        if (marker.ClassificationIdentifier == derived.ClassificationIdentifier && marker.Name == derived.Name &&
            marker.Latitude == derived.Latitude && marker.Longitude == derived.Longitude && marker.Type == derived.Type &&
            marker.Description == derived.Description && marker.AddressId == derived.AddressId &&
            marker.AddressClassificationIdentifier == derived.AddressClassificationIdentifier &&
            marker.NameProperty == derived.NameProperty && marker.NameFromAddress == derived.NameFromAddress &&
            marker.TypeProperty == derived.TypeProperty && marker.DescriptionProperty == derived.DescriptionProperty &&
            marker.LatitudeProperty == derived.LatitudeProperty && marker.LongitudeProperty == derived.LongitudeProperty)
            return false;

        marker.ClassificationIdentifier = derived.ClassificationIdentifier;
        marker.Name = derived.Name;
        marker.Latitude = derived.Latitude;
        marker.Longitude = derived.Longitude;
        marker.Type = derived.Type;
        marker.Description = derived.Description;
        marker.AddressId = derived.AddressId;
        marker.AddressClassificationIdentifier = derived.AddressClassificationIdentifier;
        marker.NameProperty = derived.NameProperty;
        marker.NameFromAddress = derived.NameFromAddress;
        marker.TypeProperty = derived.TypeProperty;
        marker.DescriptionProperty = derived.DescriptionProperty;
        marker.LatitudeProperty = derived.LatitudeProperty;
        marker.LongitudeProperty = derived.LongitudeProperty;
        marker.UpdatedAt = derived.UpdatedAt;
        return true;
    }

    private double[] Coordinates(IReadOnlyDictionary<string, string> values) =>
        NodePropertyDecoder.ReadCoordinates(values, Candidates(Address, "Latitude"), Candidates(Address, "Longitude"));

    private static IReadOnlyList<string> Candidates(ClassificationOptions classification, string propertyKey) =>
        classification.Properties.TryGetValue(propertyKey, out var candidates) ? candidates : [];

    private static string Truncate(string value) =>
        value.Length <= BuildingLocation.TextMaxLength ? value : value[..BuildingLocation.TextMaxLength];

    /// <summary>An address that places a building, with its values and coordinates.</summary>
    private sealed record PlacingAddress(ProjectedNode Node, IReadOnlyDictionary<string, string> Values)
    {
        public double[] Coordinates { get; init; } = [];
    }
}
