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
/// A building with everything the marker popup shows: the minimal fields, the description and the
/// other values of the building and its address the user may read.
/// </summary>
public class FullBuildingDTO : MinimalBuildingDTO
{
    /// <summary>The description of the building; empty when there is none, null when the user may not read it.</summary>
    public string? Description { get; set; }

    /// <summary>The node id of the address that places the building.</summary>
    [Required]
    public required string AddressId { get; set; }

    /// <summary>The other values of the building and its address, by property label.</summary>
    [Required]
    public required Dictionary<string, object?> Metadata { get; set; }

    /// <summary>Maps a marker as the user may see it, and its values.</summary>
    public static FullBuildingDTO FromDomain(ReadableBuilding building, Dictionary<string, object?> metadata)
    {
        ArgumentNullException.ThrowIfNull(building);
        ArgumentNullException.ThrowIfNull(metadata);

        return new FullBuildingDTO
        {
            Id = building.Marker.Id,
            UseCaseId = building.Marker.UseCaseId,
            Classification = building.Marker.ClassificationIdentifier,
            Name = building.Name,
            Latitude = building.Marker.Latitude,
            Longitude = building.Marker.Longitude,
            Type = building.Type,
            Description = building.Description,
            AddressId = building.Marker.AddressId,
            Metadata = metadata,
        };
    }
}
