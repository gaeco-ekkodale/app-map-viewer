// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Gaeco.MapViewer.Domain.Models;
using Shouldly;
using Gaeco.MapViewer.Infrastructure.Tests.Shared;
using Gaeco.MapViewer.Infrastructure.Tests.Shared.Builders;

namespace Gaeco.MapViewer.Infrastructure.Tests.Unit.Context;

public class MapServiceDbContextTests : TestContextBase
{
    [Fact]
    public void OnModelCreating_ShouldConfigureBuildingLocationPrimaryKey()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var entityType = context.Model.FindEntityType(typeof(BuildingLocation));

        // Assert
        entityType.ShouldNotBeNull();
        var primaryKey = entityType.FindPrimaryKey();
        primaryKey.ShouldNotBeNull();
        primaryKey.Properties.Select(p => p.Name).ShouldBe(["UseCaseId", "Id"]);
    }

    [Fact]
    public void OnModelCreating_ShouldConfigureBuildingLocationEntity()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var entityType = context.Model.FindEntityType(typeof(BuildingLocation));

        // Assert
        entityType.ShouldNotBeNull();
        entityType.ClrType.ShouldBe(typeof(BuildingLocation));
        
        var tableName = entityType.GetTableName();
        tableName.ShouldNotBeNull();
        
        entityType.FindProperty("Id").ShouldNotBeNull();
        entityType.FindProperty("Name").ShouldNotBeNull();
        entityType.FindProperty("Latitude").ShouldNotBeNull();
        entityType.FindProperty("Longitude").ShouldNotBeNull();
        entityType.FindProperty("Type").ShouldNotBeNull();
        entityType.FindProperty("UpdatedAt").ShouldNotBeNull();
        entityType.FindProperty("AddressId").ShouldNotBeNull();
    }

    [Fact]
    public void Constructor_ShouldAcceptDbContextOptions()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<MapServiceDbContext>()
            .UseInMemoryDatabase("test-db")
            .Options;

        // Act & Assert
        using var context = new MapServiceDbContext(options);
        context.ShouldNotBeNull();
    }

    [Fact]
    public void BuildingLocations_ShouldBeDbSetProperty()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var buildingLocations = context.BuildingLocations;

        // Assert
        buildingLocations.ShouldNotBeNull();
        buildingLocations.ShouldBeAssignableTo<DbSet<BuildingLocation>>();
    }

    [Fact]
    public void Context_ShouldAllowBasicCrudOperations()
    {
        // Arrange
        using var context = CreateContext();
        var buildingLocation = new BuildingLocationBuilder()
            .WithName("Test Building")
            .WithType("Office")
            .Build();

        // Act
        context.BuildingLocations.Add(buildingLocation);
        var addedEntries = context.SaveChanges();

        // Assert
        addedEntries.ShouldBe(1);

        // Act
        var retrieved = context.BuildingLocations.FirstOrDefault(b => b.Id == buildingLocation.Id);

        // Assert
        retrieved.ShouldNotBeNull();
        retrieved.Name.ShouldBe(buildingLocation.Name);
        retrieved.Latitude.ShouldBe(buildingLocation.Latitude);
        retrieved.Longitude.ShouldBe(buildingLocation.Longitude);
        retrieved.Type.ShouldBe(buildingLocation.Type);
    }
}