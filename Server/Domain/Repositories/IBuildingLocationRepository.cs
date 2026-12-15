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

namespace Gaeco.MapViewer.Domain.Repositories;

/// <summary>
/// Reads the building markers a user may see: those of the given use cases in which one of the
/// user's groups has a right on the building's classification. A building in several such use cases
/// is returned once per use case, in use case order; which of its fields the user may read is up to
/// the caller.
/// </summary>
public interface IBuildingLocationRepository
{
    /// <summary>Every visible marker.</summary>
    Task<IReadOnlyList<BuildingLocation>> GetVisibleAsync(
        IReadOnlyCollection<Guid> useCaseIds, IReadOnlyCollection<Guid> userGroupIds, CancellationToken cancellationToken = default);

    /// <summary>The visible markers inside the bounding box.</summary>
    Task<IReadOnlyList<BuildingLocation>> GetVisibleInBoundsAsync(
        IReadOnlyCollection<Guid> useCaseIds, IReadOnlyCollection<Guid> userGroupIds, double north, double south, double west, double east,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The visible markers of the building with this node id, or of the one the address with this
    /// node id places; those of the building's own id first.
    /// </summary>
    Task<IReadOnlyList<BuildingLocation>> FindVisibleAsync(
        IReadOnlyCollection<Guid> useCaseIds, IReadOnlyCollection<Guid> userGroupIds, string nodeId, CancellationToken cancellationToken = default);

    /// <summary>The visible markers of the buildings with these node ids.</summary>
    Task<IReadOnlyList<BuildingLocation>> GetVisibleByIdsAsync(
        IReadOnlyCollection<Guid> useCaseIds, IReadOnlyCollection<Guid> userGroupIds, IReadOnlyCollection<string> buildingIds,
        CancellationToken cancellationToken = default);
}
