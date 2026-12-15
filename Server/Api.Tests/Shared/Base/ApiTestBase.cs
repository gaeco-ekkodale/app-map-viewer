// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.Tests.Shared.Builders;
using Gaeco.MapViewer.Api.Tests.Shared.Fixtures;
using Gaeco.MapViewer.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Gaeco.MapViewer.Api.Tests.Shared.Base;

/// <summary>
/// Base class for API integration tests.
/// Provides a clean database and HTTP client for every individual test via IAsyncLifetime.
/// </summary>
public abstract class ApiTestBase : IClassFixture<ApiWebApplicationFactory>, IAsyncLifetime
{
    protected readonly ApiWebApplicationFactory Factory;
    protected readonly HttpClient Client;

    protected ApiTestBase(ApiWebApplicationFactory factory)
    {
        Factory = factory;
        Client = Factory.CreateClient();
    }

    /// <summary>
    /// Resets the database to a clean state before each test.
    /// </summary>
    public ValueTask InitializeAsync()
    {
        Factory.GraphProgress.Show(TestBuildings.UseCaseId);
        Factory.SeedDatabase(context =>
            context.AddRights(TestBuildings.UseCaseId, ApiWebApplicationFactory.TestGroup, TestBuildings.BuildingClass));
        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// Gets the database context for test data setup and verification.
    /// </summary>
    protected MapServiceDbContext GetDbContext()
    {
        var scope = Factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<MapServiceDbContext>();
    }

    /// <summary>
    /// Seeds test data into the database.
    /// </summary>
    protected void SeedData(Action<MapServiceDbContext> seedAction)
    {
        using var context = GetDbContext();
        seedAction(context);
        context.SaveChanges();
    }

    public ValueTask DisposeAsync()
    {
        Client?.Dispose();
        return ValueTask.CompletedTask;
    }
}