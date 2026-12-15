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

namespace Gaeco.MapViewer.Domain.Tests.Shared.Builders;

/// <summary>
/// Domain-specific builder for creating BuildingLocation test objects.
/// Focuses on business rules and valid domain state creation.
/// </summary>
public class BuildingLocationDomainBuilder
{
    private string _id = Guid.NewGuid().ToString();
    private Guid _useCaseId = new("11111111-1111-1111-1111-111111111111");
    // Its own id, so a test that mixes up building and address id cannot pass by accident.
    private string _addressId = Guid.NewGuid().ToString();
    private string _classificationIdentifier = "https://ibpdi.org/ontology/2.0/Building";
    private string _addressClassificationIdentifier = "https://ibpdi.org/ontology/2.0/Address";
    private string _description = string.Empty;
    private string _name = "Default Building";
    private double _latitude = 52.5200; // Berlin coordinates as default
    private double _longitude = 13.4050;
    private string _type = "Office";
    private DateTimeOffset _updatedAt = DateTimeOffset.UtcNow;

    /// <summary>
    /// Creates a new builder with default valid values.
    /// </summary>
    public static BuildingLocationDomainBuilder Create() => new();

    /// <summary>
    /// Creates a builder with a specific ID.
    /// </summary>
    public static BuildingLocationDomainBuilder WithId(string id) => new BuildingLocationDomainBuilder().SetId(id);

    /// <summary>
    /// Creates a builder with coordinates at the North Pole (extreme latitude).
    /// </summary>
    public static BuildingLocationDomainBuilder AtNorthPole() => new BuildingLocationDomainBuilder()
        .SetLatitude(90.0)
        .SetLongitude(0.0);

    /// <summary>
    /// Creates a builder with coordinates at the South Pole (extreme latitude).
    /// </summary>
    public static BuildingLocationDomainBuilder AtSouthPole() => new BuildingLocationDomainBuilder()
        .SetLatitude(-90.0)
        .SetLongitude(0.0);

    /// <summary>
    /// Creates a builder with coordinates at the International Date Line (extreme longitude).
    /// </summary>
    public static BuildingLocationDomainBuilder AtDateLine() => new BuildingLocationDomainBuilder()
        .SetLatitude(0.0)
        .SetLongitude(180.0);

    /// <summary>
    /// Creates a builder with coordinates at the Prime Meridian.
    /// </summary>
    public static BuildingLocationDomainBuilder AtPrimeMeridian() => new BuildingLocationDomainBuilder()
        .SetLatitude(0.0)
        .SetLongitude(0.0);

    public BuildingLocationDomainBuilder SetId(string id)
    {
        _id = id;
        return this;
    }

    public BuildingLocationDomainBuilder SetName(string name)
    {
        _name = name;
        return this;
    }

    public BuildingLocationDomainBuilder SetLatitude(double latitude)
    {
        _latitude = latitude;
        return this;
    }

    public BuildingLocationDomainBuilder SetLongitude(double longitude)
    {
        _longitude = longitude;
        return this;
    }

    public BuildingLocationDomainBuilder SetType(string type)
    {
        _type = type;
        return this;
    }

    public BuildingLocationDomainBuilder SetAddressId(string addressId)
    {
        _addressId = addressId;
        return this;
    }

    public BuildingLocationDomainBuilder SetUseCaseId(Guid useCaseId)
    {
        _useCaseId = useCaseId;
        return this;
    }

    public BuildingLocationDomainBuilder SetDescription(string description)
    {
        _description = description;
        return this;
    }

    public BuildingLocationDomainBuilder SetUpdatedAt(DateTimeOffset updatedAt)
    {
        _updatedAt = updatedAt;
        return this;
    }

    /// <summary>
    /// Sets coordinates to specific geographic locations for testing.
    /// </summary>
    public BuildingLocationDomainBuilder SetCoordinates(double latitude, double longitude)
    {
        _latitude = latitude;
        _longitude = longitude;
        return this;
    }

    /// <summary>
    /// Sets coordinates to Berlin (default test city).
    /// </summary>
    public BuildingLocationDomainBuilder InBerlin() => SetCoordinates(52.5200, 13.4050);

    /// <summary>
    /// Sets coordinates to New York.
    /// </summary>
    public BuildingLocationDomainBuilder InNewYork() => SetCoordinates(40.7128, -74.0060);

    /// <summary>
    /// Sets coordinates to Tokyo.
    /// </summary>
    public BuildingLocationDomainBuilder InTokyo() => SetCoordinates(35.6762, 139.6503);

    /// <summary>
    /// Builds the BuildingLocation with current configuration.
    /// </summary>
    /// <remarks>
    /// The key is the use case and the building's node id, assigned by whoever produced the node, so a
    /// test simply states the one it wants to assert on.
    /// </remarks>
    public BuildingLocation Build() =>
        new()
        {
            Id = _id,
            UseCaseId = _useCaseId,
            ClassificationIdentifier = _classificationIdentifier,
            AddressId = _addressId,
            AddressClassificationIdentifier = _addressClassificationIdentifier,
            Name = _name,
            Latitude = _latitude,
            Longitude = _longitude,
            Type = _type,
            Description = _description,
            LatitudeProperty = "Latitude",
            LongitudeProperty = "Longitude",
            UpdatedAt = _updatedAt,
        };
}