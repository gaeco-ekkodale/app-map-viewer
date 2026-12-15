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

namespace Gaeco.MapViewer.Infrastructure.Tests.Shared.Builders;

/// <summary>
/// Builds a <see cref="BuildingLocation"/> for a repository or context test.
/// </summary>
/// <remarks>
/// A marker is derived state: the projection writes it from the nodes and edges it has stored, and
/// nothing else produces one. These tests are about storing and reading the row, so the builder
/// hands out a plausible one directly rather than going through the projection.
/// </remarks>
public sealed class BuildingLocationBuilder
{
    private string _id = Guid.NewGuid().ToString();
    private string _name = "Map Test Building 1";
    private double _latitude = 50.1321;
    private double _longitude = 20.325;
    private string _type = "Building";
    private DateTimeOffset _updatedAt =
        new(new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), TimeSpan.Zero);
    private Guid _useCaseId = new("51f39c15-4528-4cc8-adf1-f767035ef34d");
    private string _classificationIdentifier = "https://ibpdi.org/ontology/2.0/Building";
    private string? _addressId;
    private string _addressClassificationIdentifier = "https://ibpdi.org/ontology/2.0/Address";
    private string _description = string.Empty;

    public BuildingLocationBuilder WithId(string id)
    {
        _id = id;
        return this;
    }

    public BuildingLocationBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public BuildingLocationBuilder WithCoordinates(double latitude, double longitude)
    {
        _latitude = latitude;
        _longitude = longitude;
        return this;
    }

    public BuildingLocationBuilder WithLatitude(double latitude)
    {
        _latitude = latitude;
        return this;
    }

    public BuildingLocationBuilder WithLongitude(double longitude)
    {
        _longitude = longitude;
        return this;
    }

    public BuildingLocationBuilder WithType(string type)
    {
        _type = type;
        return this;
    }

    public BuildingLocationBuilder WithUpdatedAt(DateTimeOffset updatedAt)
    {
        _updatedAt = updatedAt;
        return this;
    }

    public BuildingLocationBuilder WithUseCaseId(Guid useCaseId)
    {
        _useCaseId = useCaseId;
        return this;
    }

    public BuildingLocationBuilder WithClassificationIdentifier(string classificationIdentifier)
    {
        _classificationIdentifier = classificationIdentifier;
        return this;
    }

    public BuildingLocationBuilder WithAddressId(string addressId)
    {
        _addressId = addressId;
        return this;
    }

    public BuildingLocationBuilder WithAddressClassificationIdentifier(string classificationIdentifier)
    {
        _addressClassificationIdentifier = classificationIdentifier;
        return this;
    }

    public BuildingLocationBuilder WithDescription(string description)
    {
        _description = description;
        return this;
    }

    public BuildingLocationBuilder Clone()
    {
        return new BuildingLocationBuilder()
            .WithId(_id)
            .WithName(_name)
            .WithCoordinates(_latitude, _longitude)
            .WithType(_type)
            .WithUpdatedAt(_updatedAt)
            .WithUseCaseId(_useCaseId)
            .WithClassificationIdentifier(_classificationIdentifier)
            .WithAddressId(AddressId)
            .WithAddressClassificationIdentifier(_addressClassificationIdentifier)
            .WithDescription(_description);
    }

    /// <summary>
    /// The address the building is placed by, defaulting to an id of its own so two rows built
    /// without one do not appear to share an address.
    /// </summary>
    private string AddressId => _addressId ??= Guid.NewGuid().ToString();

    /// <summary>
    /// Builds the entity.
    /// </summary>
    public BuildingLocation Build()
    {
        return new BuildingLocation
        {
            Id = _id,
            UseCaseId = _useCaseId,
            ClassificationIdentifier = _classificationIdentifier,
            AddressId = AddressId,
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
}
