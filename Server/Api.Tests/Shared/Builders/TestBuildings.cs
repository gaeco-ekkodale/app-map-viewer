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
using Gaeco.Access.Projection;

namespace Gaeco.MapViewer.Api.Tests.Shared.Builders;

/// <summary>
/// Builds <see cref="BuildingLocation"/> rows for seeding the API tests.
/// </summary>
/// <remarks>
/// The key is the building's node GUID, so a test seeds a row under the ID it wants to ask for.
/// Nothing is derived any more - the platform assigns node IDs, and this service uses them as they
/// arrive.
/// </remarks>
public static class TestBuildings
{
    public static readonly Guid UseCaseId = new("51f39c15-4528-4cc8-adf1-f767035ef34d");
    public const string BuildingClass = "https://ibpdi.org/ontology/2.0/Building";
    public const string AddressClass = "https://ibpdi.org/ontology/2.0/Address";
    public const string Name = "https://ibpdi.org/ontology/2.0/Building/Name";
    public const string Type = "https://ibpdi.org/ontology/2.0/Building/Primary_type";
    public const string Description = "https://ibpdi.org/ontology/2.0/Building/Description";
    public const string Latitude = "https://ibpdi.org/ontology/2.0/Address/Latitude";
    public const string Longitude = "https://ibpdi.org/ontology/2.0/Address/Longitude";

    /// <summary>Read rights on every property a marker shows.</summary>
    public static readonly IReadOnlyList<ClassificationPropertyRight> MarkerRights =
    [
        new(BuildingClass, Name, "Read"),
        new(BuildingClass, Type, "Read"),
        new(BuildingClass, Description, "Read"),
        new(AddressClass, Latitude, "Read"),
        new(AddressClass, Longitude, "Read"),
    ];

    /// <summary>
    /// A projected building with the given key and the values a test cares about.
    /// </summary>
    public static BuildingLocation Create(
        string id,
        string name,
        double latitude,
        double longitude,
        string type = "office",
        string description = "",
        DateTimeOffset? updatedAt = null)
        => new()
        {
            Id = id,
            UseCaseId = UseCaseId,
            ClassificationIdentifier = BuildingClass,
            AddressId = $"address-of-{id}",
            AddressClassificationIdentifier = AddressClass,
            Name = name,
            Latitude = latitude,
            Longitude = longitude,
            Type = type,
            Description = description,
            NameProperty = Name,
            TypeProperty = Type,
            DescriptionProperty = Description,
            LatitudeProperty = Latitude,
            LongitudeProperty = Longitude,
            UpdatedAt = updatedAt ?? DateTimeOffset.UtcNow,
        };
}
