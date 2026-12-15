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
using System.ComponentModel.DataAnnotations;

namespace Gaeco.MapViewer.Api.DTOs;

/// <summary>The buildings of a portfolio: the markers, and the buildings the map cannot place.</summary>
public class PortfolioBuildingsDTO
{
    /// <summary>The markers of the portfolio's buildings.</summary>
    [Required]
    public required IReadOnlyList<MinimalBuildingDTO> Markers { get; set; }

    /// <summary>The portfolio's buildings without a marker: no address with coordinates the user may read.</summary>
    [Required]
    public required IReadOnlyList<UnplacedBuildingDTO> Unplaced { get; set; }

    /// <summary>Maps the buildings as the user may see them.</summary>
    public static PortfolioBuildingsDTO FromDomain(PortfolioBuildingList list)
    {
        ArgumentNullException.ThrowIfNull(list);

        return new PortfolioBuildingsDTO
        {
            Markers = [.. list.Placed.Select(MinimalBuildingDTO.FromDomain)],
            Unplaced = [.. list.Unplaced.Select(b => new UnplacedBuildingDTO
            {
                Id = b.Id,
                UseCaseId = b.UseCaseId,
                Classification = b.Classification,
                Name = b.Name,
            })],
        };
    }
}

/// <summary>A building of a portfolio the map cannot place.</summary>
public class UnplacedBuildingDTO
{
    /// <summary>The building's node id.</summary>
    [Required]
    public required string Id { get; set; }

    /// <summary>The use case the building was read from.</summary>
    [Required]
    public required Guid UseCaseId { get; set; }

    /// <summary>The classification of the building node.</summary>
    [Required]
    public required string Classification { get; set; }

    /// <summary>The name; null when there is none or the user may not read it.</summary>
    public string? Name { get; set; }
}
