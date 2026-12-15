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

/// <summary>
/// A building with what a marker needs: where to draw it and how to label it.
/// </summary>
/// <remarks>
/// What a viewport query returns, one per marker. The rest is fetched per building through
/// <see cref="FullBuildingDTO"/> when a marker is opened.
/// </remarks>
public class MinimalBuildingDTO
{
    /// <summary>The building's node id.</summary>
    [Required]
    public required string Id { get; set; }

    /// <summary>The use case the marker was read from.</summary>
    [Required]
    public required Guid UseCaseId { get; set; }

    /// <summary>The classification of the building node.</summary>
    [Required]
    public required string Classification { get; set; }

    /// <summary>The name to label the marker with; null when the user may not read it.</summary>
    public string? Name { get; set; }

    /// <summary>Latitude of the building's address.</summary>
    [Required]
    public required double Latitude { get; set; }

    /// <summary>Longitude of the building's address.</summary>
    [Required]
    public required double Longitude { get; set; }

    /// <summary>The marker type to draw; null when the user may not read it.</summary>
    public string? Type { get; set; }

    /// <summary>Maps a marker as the user may see it.</summary>
    public static MinimalBuildingDTO FromDomain(ReadableBuilding building)
    {
        ArgumentNullException.ThrowIfNull(building);

        return new MinimalBuildingDTO
        {
            Id = building.Marker.Id,
            UseCaseId = building.Marker.UseCaseId,
            Classification = building.Marker.ClassificationIdentifier,
            Name = building.Name,
            Latitude = building.Marker.Latitude,
            Longitude = building.Marker.Longitude,
            Type = building.Type,
        };
    }
}
