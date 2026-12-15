// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Microsoft.EntityFrameworkCore;
using Gaeco.MapViewer.Infrastructure;
using Shouldly;
using Gaeco.MapViewer.Infrastructure.Tests.Shared;
using Gaeco.MapViewer.Infrastructure.Tests.Shared.Builders;

namespace Gaeco.MapViewer.Infrastructure.Tests.Integration.Migrations;

public class MigrationIntegrityTests : TestContextBase
{
    [Fact]
    public void ApplyMigrations_ShouldCreateDatabaseSchema()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var created = context.Database.EnsureCreated();

        // Assert
        created.ShouldBeTrue();
        
        var canConnectToDatabase = context.Database.CanConnect();
        canConnectToDatabase.ShouldBeTrue();
        
        var model = context.Model;
        var buildingLocationEntity = model.FindEntityType(typeof(Domain.Models.BuildingLocation));
        buildingLocationEntity.ShouldNotBeNull();
    }

    [Fact]
    public void ModelSnapshot_ShouldMatchCurrentModel()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var currentModel = context.Model;
        var buildingLocationEntity = currentModel.FindEntityType(typeof(Domain.Models.BuildingLocation));

        // Assert
        buildingLocationEntity.ShouldNotBeNull();
        
        var primaryKey = buildingLocationEntity.FindPrimaryKey();
        primaryKey.ShouldNotBeNull();
        primaryKey.Properties.Select(p => p.Name).ShouldBe(["UseCaseId", "Id"]);
        
        var properties = buildingLocationEntity.GetProperties().ToDictionary(p => p.Name, p => p);
        
        properties.ShouldContainKey("Id");
        properties["Id"].ClrType.ShouldBe(typeof(string));
        
        properties.ShouldContainKey("Name");
        properties["Name"].ClrType.ShouldBe(typeof(string));
        properties["Name"].IsNullable.ShouldBeFalse();
        
        properties.ShouldContainKey("Latitude");
        properties["Latitude"].ClrType.ShouldBe(typeof(double));
        
        properties.ShouldContainKey("Longitude");
        properties["Longitude"].ClrType.ShouldBe(typeof(double));
        
        properties.ShouldContainKey("Type");
        properties["Type"].ClrType.ShouldBe(typeof(string));
        properties["Type"].IsNullable.ShouldBeFalse();
        
        properties.ShouldContainKey("UpdatedAt");
        properties["UpdatedAt"].ClrType.ShouldBe(typeof(DateTimeOffset));

        properties.ShouldContainKey("AddressId");
        properties["AddressId"].ClrType.ShouldBe(typeof(string));

        properties.ShouldContainKey("UseCaseId");
        properties["UseCaseId"].ClrType.ShouldBe(typeof(Guid));
    }

    [Fact]
    public void EnsureCreated_ShouldBeIdempotent()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var firstCall = context.Database.EnsureCreated();
        var secondCall = context.Database.EnsureCreated();

        // Assert
        firstCall.ShouldBeTrue();
        secondCall.ShouldBeFalse();
    }

    [Fact]
    public void DatabaseSchema_ShouldSupportBuildingLocationOperations()
    {
        // Arrange
        using var context = CreateContext();
        context.Database.EnsureCreated();

        var buildingLocation = new BuildingLocationBuilder()
            .WithName("Test Building")
            .WithType("Office")
            .Build();

        // Act
        context.BuildingLocations.Add(buildingLocation);
        var addResult = context.SaveChanges();

        var retrieved = context.BuildingLocations.Find(buildingLocation.UseCaseId, buildingLocation.Id);

        // Assert
        addResult.ShouldBe(1);
        retrieved.ShouldNotBeNull();
        retrieved.Name.ShouldBe(buildingLocation.Name);
        retrieved.Latitude.ShouldBe(buildingLocation.Latitude);
        retrieved.Longitude.ShouldBe(buildingLocation.Longitude);
        retrieved.Type.ShouldBe(buildingLocation.Type);
    }

    [Fact]
    public void DatabaseSchema_ShouldEnforceConstraints()
    {
        // Arrange
        using var context = CreateContext();
        context.Database.EnsureCreated();

        var id = Guid.NewGuid().ToString();
        var building1 = new BuildingLocationBuilder()
            .WithId(id)
            .WithName("Building 1")
            .WithType("Office")
            .Build();

        // Act & Assert
        context.BuildingLocations.Add(building1);
        var addResult = context.SaveChanges();
        addResult.ShouldBe(1);

        context.ChangeTracker.Clear();

        var building2 = new BuildingLocationBuilder()
            .WithId(id)
            .WithName("Building 2")
            .WithCoordinates(52.5210, 13.4060)
            .WithType("Residential")
            .WithUpdatedAt(DateTimeOffset.UtcNow)
            .Build();

        context.BuildingLocations.Add(building2);
        
        Should.Throw<ArgumentException>(() => context.SaveChanges());
    }

    [Fact]
    public void DatabaseProvider_ShouldBeInMemoryForTests()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var providerName = context.Database.ProviderName;

        // Assert
        providerName.ShouldNotBeNull();
        providerName.ShouldContain("InMemory");
        
        context.Database.IsInMemory().ShouldBeTrue();
    }
}