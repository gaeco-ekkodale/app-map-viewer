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
using Gaeco.MapViewer.Api.Helpers;
using Gaeco.MapViewer.Api.Options;
using Gaeco.Graph.Projection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Gaeco.MapViewer.Api.Services;

/// <summary>
/// Serves a single building from the service's own projections: the marker, and the values of the
/// building and address nodes, limited to the properties the user's groups may read in the marker's
/// use case.
/// </summary>
public class FullBuildingService(
    IVisibleBuildings buildings,
    IGraphQueries graph,
    IOptions<GuidelineOptions> guidelineOptions) : IFullBuildingService
{
    /// <inheritdoc />
    public async Task<FullBuildingDTO?> GetFullBuildingAsync(string nodeId, CancellationToken cancellationToken)
    {
        var building = await buildings.FindAsync(nodeId, cancellationToken);
        if (building is null)
            return null;

        var marker = building.Marker;
        var nodes = await graph.Nodes
            .Where(n => n.UseCaseId == marker.UseCaseId && (n.NodeId == marker.Id || n.NodeId == marker.AddressId))
            .ToListAsync(cancellationToken);

        // The building first: an address value under the same label is listed under its full identifier.
        var values = nodes
            .OrderBy(n => n.NodeId == marker.Id ? 0 : 1)
            .SelectMany(n => NodeValues.Of(n.Values).Where(v => building.Readable.Contains((n.Classification, v.Key))));

        return FullBuildingDTO.FromDomain(building, MetadataOf(values));
    }

    private Dictionary<string, object?> MetadataOf(IEnumerable<KeyValuePair<string, string>> values)
    {
        var alreadyShown = ShownAsOwnField();
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);

        foreach (var (identifier, value) in values)
        {
            if (string.IsNullOrWhiteSpace(value))
                continue;

            var label = NodePropertyDecoder.LastSegmentOf(identifier);

            if (alreadyShown.Contains(label) || alreadyShown.Contains(identifier))
                continue;

            // Two identifiers can share a last segment (a shared property and a classification's
            // own one). The first keeps the short label; the other is listed under its full identifier.
            if (!metadata.TryAdd(label, value))
                metadata.TryAdd(identifier, value);
        }

        return metadata;
    }

    /// <summary>The configured properties the popup shows as fields of their own.</summary>
    private HashSet<string> ShownAsOwnField()
    {
        var classifications = guidelineOptions.Value.Classifications;

        // Case-insensitive: a candidate is configured by hand, the identifier comes from the guideline.
        var shown = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var candidates in classifications.Building.Properties.Values)
            shown.UnionWith(candidates);

        foreach (var candidates in classifications.Address.Properties.Values)
            shown.UnionWith(candidates);

        return shown;
    }
}
