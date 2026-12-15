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
using Gaeco.Access.Projection;
using Gaeco.Access.Projection.Entities;
using Gaeco.Graph.Contracts;
using Gaeco.Graph.Projection;
using Gaeco.MapViewer.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Gaeco.MapViewer.Api.Services;

/// <summary>A building of a portfolio without a marker the user may see.</summary>
/// <param name="Id">The building's node id.</param>
/// <param name="UseCaseId">The use case the building was read from.</param>
/// <param name="Classification">The classification of the building node.</param>
/// <param name="Name">The name, or null when there is none or the user may not read it.</param>
public sealed record UnplacedBuilding(string Id, Guid UseCaseId, string Classification, string? Name);

/// <summary>The buildings of a portfolio: those with a marker and those without.</summary>
public sealed record PortfolioBuildingList(IReadOnlyList<ReadableBuilding> Placed, IReadOnlyList<UnplacedBuilding> Unplaced);

/// <summary>The buildings of a portfolio as the current user may see them.</summary>
public interface IPortfolioBuildings
{
    /// <summary>
    /// The buildings of the portfolio with this node id; <see langword="null"/> when the user may see
    /// no such portfolio.
    /// </summary>
    Task<PortfolioBuildingList?> GetAsync(string portfolioId, CancellationToken cancellationToken);
}

/// <inheritdoc />
/// <remarks>
/// The portfolio must be active in a use case the projection reads, and one of the user's groups must
/// have a right on its classification there. Its buildings are the active building nodes related to it
/// by a configured predicate in those use cases. A building without a visible marker is listed when the
/// user has a right on its classification; its name only with a right on the name's property.
/// </remarks>
public sealed class PortfolioBuildings(
    MapServiceDbContext db,
    IGraphQueries graph,
    IVisibleBuildings buildings,
    IAccessCatalog access,
    ICurrentUserGroups userGroups,
    IGraphProjectionProgress progress,
    IOptions<PortfolioOptions> portfolioOptions,
    IOptions<GuidelineOptions> guidelineOptions) : IPortfolioBuildings
{
    /// <inheritdoc />
    public async Task<PortfolioBuildingList?> GetAsync(string portfolioId, CancellationToken cancellationToken)
    {
        var portfolio = portfolioOptions.Value;
        var building = guidelineOptions.Value.Classifications.Building;
        var groups = await userGroups.GetAsync(cancellationToken);
        Guid[] read = [.. progress.Current.UseCases];

        var found = await graph.Nodes
            .Where(n => read.Contains(n.UseCaseId) && n.NodeId == portfolioId
                        && n.Classification == portfolio.ClassType && n.Status == NodeStatus.Active)
            .Select(n => n.UseCaseId)
            .ToListAsync(cancellationToken);

        // The classifications the user has a right on, per use case: a rights row exists only while it grants something.
        var granted = (await db.Set<ProjectedClassificationRights>().AsNoTracking()
                .Where(r => found.Contains(r.UseCaseId) && groups.Contains(r.UserGroupId)
                            && (r.ClassificationIdentifier == portfolio.ClassType || r.ClassificationIdentifier == building.ClassType))
                .Select(r => new { r.UseCaseId, r.ClassificationIdentifier })
                .ToListAsync(cancellationToken))
            .Select(r => (r.UseCaseId, r.ClassificationIdentifier))
            .ToHashSet();

        var useCases = found.Where(u => granted.Contains((u, portfolio.ClassType))).ToList();
        if (useCases.Count == 0)
            return null;

        var predicates = portfolio.BuildingRelations;
        var related = (await graph.VisibleRelations
                .Where(r => useCases.Contains(r.UseCaseId) && predicates.Contains(r.Predicate)
                            && (r.Subject == portfolioId || r.Object == portfolioId))
                .Select(r => new { r.Subject, r.Object })
                .ToListAsync(cancellationToken))
            .Select(r => r.Subject == portfolioId ? r.Object : r.Subject)
            .ToHashSet(StringComparer.Ordinal);

        var placed = await buildings.GetByIdsAsync(related, cancellationToken);
        var placedIds = placed.Select(b => b.Marker.Id).ToHashSet(StringComparer.Ordinal);
        var rest = related.Where(id => !placedIds.Contains(id)).ToList();

        var unplaced = new List<UnplacedBuilding>();
        if (rest.Count > 0)
        {
            var nodes = await graph.Nodes
                .Where(n => useCases.Contains(n.UseCaseId) && rest.Contains(n.NodeId)
                            && n.Classification == building.ClassType && n.Status == NodeStatus.Active)
                .OrderBy(n => n.UseCaseId).ThenBy(n => n.NodeId)
                .ToListAsync(cancellationToken);

            var nameCandidates = building.Properties.TryGetValue("Name", out var candidates) ? candidates : [];
            var readable = new Dictionary<Guid, IReadOnlySet<(string, string)>>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var node in nodes)
            {
                if (!granted.Contains((node.UseCaseId, building.ClassType)) || !seen.Add(node.NodeId))
                    continue;

                if (!readable.TryGetValue(node.UseCaseId, out var rights))
                {
                    rights = (await access.GetEffectiveRightsAsync(node.UseCaseId, groups, [building.ClassType], cancellationToken))
                        .Select(r => (r.ClassificationIdentifier, r.PropertyIdentifier))
                        .ToHashSet();
                    readable[node.UseCaseId] = rights;
                }

                var name = NodePropertyDecoder.FindFirst(NodeValues.Of(node.Values), nameCandidates);
                var readableName = name is { } n && rights.Contains((node.Classification, n.Identifier)) ? n.Value : null;
                unplaced.Add(new UnplacedBuilding(node.NodeId, node.UseCaseId, node.Classification, readableName));
            }
        }

        return new PortfolioBuildingList(placed, unplaced);
    }
}
