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

namespace Gaeco.MapViewer.Infrastructure.Tests.Shared.Ef;

public sealed class InMemoryDbContextFactory
{
    public MapServiceDbContext CreateDbContext(string? databaseName = null)
    {
        var effectiveName = string.IsNullOrWhiteSpace(databaseName)
            ? $"mapservice-tests-{Guid.NewGuid():N}"
            : databaseName;

        var options = new DbContextOptionsBuilder<MapServiceDbContext>()
            .UseInMemoryDatabase(effectiveName)
            .EnableSensitiveDataLogging()
            .Options;

        return new MapServiceDbContext(options);
    }
}