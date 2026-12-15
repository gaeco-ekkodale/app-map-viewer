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
using Gaeco.Access.Projection.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gaeco.MapViewer.Infrastructure.Repositories;

/// <inheritdoc />
public class BuildingLocationRepository(MapServiceDbContext context) : IBuildingLocationRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<BuildingLocation>> GetVisibleAsync(
        IReadOnlyCollection<Guid> useCaseIds, IReadOnlyCollection<Guid> userGroupIds, CancellationToken cancellationToken = default) =>
        await Visible(useCaseIds, userGroupIds)
            .OrderBy(b => b.UseCaseId).ThenBy(b => b.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<BuildingLocation>> GetVisibleInBoundsAsync(
        IReadOnlyCollection<Guid> useCaseIds, IReadOnlyCollection<Guid> userGroupIds, double north, double south, double west, double east,
        CancellationToken cancellationToken = default) =>
        await Visible(useCaseIds, userGroupIds)
            .Where(b => b.Latitude <= north && b.Latitude >= south && b.Longitude >= west && b.Longitude <= east)
            .OrderBy(b => b.UseCaseId).ThenBy(b => b.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<BuildingLocation>> FindVisibleAsync(
        IReadOnlyCollection<Guid> useCaseIds, IReadOnlyCollection<Guid> userGroupIds, string nodeId, CancellationToken cancellationToken = default) =>
        await Visible(useCaseIds, userGroupIds)
            .Where(b => b.Id == nodeId || b.AddressId == nodeId)
            .OrderBy(b => b.Id == nodeId ? 0 : 1)
            .ThenBy(b => b.UseCaseId)
            .ThenBy(b => b.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<BuildingLocation>> GetVisibleByIdsAsync(
        IReadOnlyCollection<Guid> useCaseIds, IReadOnlyCollection<Guid> userGroupIds, IReadOnlyCollection<string> buildingIds,
        CancellationToken cancellationToken = default) =>
        await Visible(useCaseIds, userGroupIds)
            .Where(b => buildingIds.Contains(b.Id))
            .OrderBy(b => b.UseCaseId).ThenBy(b => b.Id)
            .ToListAsync(cancellationToken);

    /// <summary>
    /// The markers of the given use cases in which one of the groups has a right on the building's
    /// classification. A rights row exists only while it grants something.
    /// </summary>
    private IQueryable<BuildingLocation> Visible(IReadOnlyCollection<Guid> useCaseIds, IReadOnlyCollection<Guid> userGroupIds)
    {
        var rights = context.Set<ProjectedClassificationRights>().AsNoTracking();
        return context.BuildingLocations.AsNoTracking()
            .Where(b => useCaseIds.Contains(b.UseCaseId))
            .Where(b => rights.Any(r =>
                r.UseCaseId == b.UseCaseId &&
                r.ClassificationIdentifier == b.ClassificationIdentifier &&
                userGroupIds.Contains(r.UserGroupId)));
    }

}
