// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Domain.Models;
using Gaeco.MapViewer.Domain.Repositories;
using Gaeco.Access.Projection;
using Gaeco.Graph.Projection;

namespace Gaeco.MapViewer.Api.Services;

/// <summary>
/// A marker as the user may see it: a field whose property the user may not read is null.
/// </summary>
/// <param name="Marker">The stored marker.</param>
/// <param name="Name">The name, or null.</param>
/// <param name="Type">The marker type, or null.</param>
/// <param name="Description">The description, or null.</param>
/// <param name="Readable">The (classification, property) pairs the user may read in the marker's use case.</param>
public sealed record ReadableBuilding(
    BuildingLocation Marker,
    string? Name,
    string? Type,
    string? Description,
    IReadOnlySet<(string Classification, string Property)> Readable);

/// <summary>
/// The markers the current user may see, with the fields the user may read, by the same rights as
/// the other values of a building.
/// </summary>
/// <remarks>
/// A marker needs its use case in <see cref="GraphProjectionProgress.UseCases"/> (a hidden use case
/// keeps its markers until it is deleted), a right on the building's classification and on both
/// coordinates of its address; without one it is left out. Name, type and description need a right
/// on the property they were read from. A building in several use cases is shown from the first that
/// lets the user see it.
/// </remarks>
public interface IVisibleBuildings
{
    /// <summary>Every visible building.</summary>
    Task<IReadOnlyList<ReadableBuilding>> GetAsync(CancellationToken cancellationToken);

    /// <summary>The visible buildings inside the bounding box.</summary>
    Task<IReadOnlyList<ReadableBuilding>> GetInBoundsAsync(
        double north, double south, double west, double east, CancellationToken cancellationToken);

    /// <summary>The visible building with this node id, or the one the address with this node id places.</summary>
    Task<ReadableBuilding?> FindAsync(string nodeId, CancellationToken cancellationToken);

    /// <summary>The visible buildings among these node ids.</summary>
    Task<IReadOnlyList<ReadableBuilding>> GetByIdsAsync(IReadOnlyCollection<string> buildingIds, CancellationToken cancellationToken);
}

/// <inheritdoc />
public sealed class VisibleBuildings(
    IBuildingLocationRepository buildings,
    IAccessCatalog access,
    ICurrentUserGroups userGroups,
    IGraphProjectionProgress progress) : IVisibleBuildings
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ReadableBuilding>> GetAsync(CancellationToken cancellationToken)
    {
        var groups = await userGroups.GetAsync(cancellationToken);
        return await ReadableAsync(await buildings.GetVisibleAsync(UseCases, groups, cancellationToken), groups, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ReadableBuilding>> GetInBoundsAsync(
        double north, double south, double west, double east, CancellationToken cancellationToken)
    {
        var groups = await userGroups.GetAsync(cancellationToken);
        var markers = await buildings.GetVisibleInBoundsAsync(UseCases, groups, north, south, west, east, cancellationToken);
        return await ReadableAsync(markers, groups, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ReadableBuilding?> FindAsync(string nodeId, CancellationToken cancellationToken)
    {
        var groups = await userGroups.GetAsync(cancellationToken);
        var readable = await ReadableAsync(await buildings.FindVisibleAsync(UseCases, groups, nodeId, cancellationToken), groups, cancellationToken);
        return readable.Count > 0 ? readable[0] : null;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ReadableBuilding>> GetByIdsAsync(IReadOnlyCollection<string> buildingIds, CancellationToken cancellationToken)
    {
        if (buildingIds.Count == 0)
            return [];
        var groups = await userGroups.GetAsync(cancellationToken);
        var markers = await buildings.GetVisibleByIdsAsync(UseCases, groups, buildingIds, cancellationToken);
        return await ReadableAsync(markers, groups, cancellationToken);
    }

    /// <summary>The use cases whose markers are shown: those the graph projection reads; an array, as the query parameter.</summary>
    private Guid[] UseCases => [.. progress.Current.UseCases];

    /// <summary>The markers the user may see, in their order, each building once.</summary>
    private async Task<IReadOnlyList<ReadableBuilding>> ReadableAsync(
        IReadOnlyList<BuildingLocation> markers, IReadOnlyCollection<Guid> groups, CancellationToken cancellationToken)
    {
        var rights = new Dictionary<Guid, IReadOnlySet<(string, string)>>();
        foreach (var useCase in markers.GroupBy(m => m.UseCaseId))
        {
            var classifications = useCase
                .SelectMany(m => new[] { m.ClassificationIdentifier, m.AddressClassificationIdentifier })
                .Distinct(StringComparer.Ordinal)
                .ToList();
            rights[useCase.Key] = (await access.GetEffectiveRightsAsync(useCase.Key, groups, classifications, cancellationToken))
                .Select(r => (r.ClassificationIdentifier, r.PropertyIdentifier))
                .ToHashSet();
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<ReadableBuilding>();
        foreach (var marker in markers)
        {
            if (seen.Contains(marker.Id) || Of(marker, rights[marker.UseCaseId]) is not { } readable)
                continue;
            seen.Add(marker.Id);
            result.Add(readable);
        }

        return result;
    }

    /// <summary>The marker as the user may see it, or null when the user may not read its coordinates.</summary>
    private static ReadableBuilding? Of(BuildingLocation marker, IReadOnlySet<(string, string)> readable)
    {
        var address = marker.AddressClassificationIdentifier;
        if (!readable.Contains((address, marker.LatitudeProperty)) || !readable.Contains((address, marker.LongitudeProperty)))
            return null;

        var building = marker.ClassificationIdentifier;
        var nameClassification = marker.NameFromAddress ? address : building;
        return new ReadableBuilding(
            marker,
            Field(marker.Name, nameClassification, marker.NameProperty),
            Field(marker.Type, building, marker.TypeProperty),
            Field(marker.Description, building, marker.DescriptionProperty),
            readable);

        // A value no property supplied (the placeholder name, the default type) is no data of the building.
        string? Field(string value, string classification, string? property) =>
            property is null || readable.Contains((classification, property)) ? value : null;
    }
}
