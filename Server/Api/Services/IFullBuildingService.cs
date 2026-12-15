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

namespace Gaeco.MapViewer.Api.Services;

/// <summary>Reads a single building with everything its popup shows.</summary>
public interface IFullBuildingService
{
    /// <summary>
    /// The building with this node id, or the one the address with this node id places, as the
    /// current user may see it; <see langword="null"/> when there is none.
    /// </summary>
    Task<FullBuildingDTO?> GetFullBuildingAsync(string nodeId, CancellationToken cancellationToken);
}
