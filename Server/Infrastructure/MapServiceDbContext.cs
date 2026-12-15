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
using Gaeco.Graph.Projection;
using Gaeco.UseCase.Projection;
using Microsoft.EntityFrameworkCore;

namespace Gaeco.MapViewer.Infrastructure;

/// <summary>
/// The Map Service's database: the building markers, and the projections of the graph state topics,
/// the use cases and the access rights, which only the packages write.
/// </summary>
public class MapServiceDbContext(DbContextOptions<MapServiceDbContext> options) : DbContext(options)
{
    /// <summary>The markers, one per building and use case.</summary>
    public DbSet<BuildingLocation> BuildingLocations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyGraphProjection(tablePrefix: "graph_");
        modelBuilder.ApplyAccessProjection(tablePrefix: "access_");
        modelBuilder.ApplyUseCaseProjection(tablePrefix: "usecase_");

        var building = modelBuilder.Entity<BuildingLocation>();

        // A building can be in several use cases, each with the values that use case may read.
        building.HasKey(b => new { b.UseCaseId, b.Id });

        // Collation "C" like the node ids and classifications of the projections, so joins use their indexes.
        building.Property(b => b.Id).UseCollation("C");
        building.Property(b => b.AddressId).UseCollation("C");
        building.Property(b => b.ClassificationIdentifier).UseCollation("C");

        // The map is drawn by viewport, so every read but the detail one is a bounding-box query.
        building.HasIndex(b => new { b.Latitude, b.Longitude });

        // A changed or deleted address finds the buildings it places.
        building.HasIndex(b => new { b.UseCaseId, b.AddressId });
    }
}
