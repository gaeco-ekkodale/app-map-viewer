// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Gaeco.MapViewer.Api.Services;
using Gaeco.MapViewer.Api.Tests.Shared.Builders;
using Gaeco.Access.Projection;
using Gaeco.Graph.Projection;
using Gaeco.MapViewer.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using NSubstitute;

namespace Gaeco.MapViewer.Api.Tests.Shared.Fixtures;

/// <summary>
/// Custom WebApplicationFactory for API integration testing.
/// Configures in-memory database and test authentication for isolated testing.
/// </summary>
public class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    // Instance field (not static) so each IClassFixture injection gets its own isolated database.
    private readonly string _databaseName = $"TestDatabase_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(config =>
        {
            // Add test configuration including required OpenTelemetry settings
            var testConfig = new Dictionary<string, string?>
            {
                // OpenTelemetry configuration (required by Program.cs)
                ["OpenTelemetry:ServiceName"] = "Gaeco.MapViewer.Api.Tests",
                ["OpenTelemetry:ServiceVersion"] = "1.0.0-test",
                ["OpenTelemetry:Environment"] = "Testing",
                ["OpenTelemetry:OtlpEndpoint"] = "http://localhost:4317",
                ["OpenTelemetry:EnableConsoleExporter"] = "false",
                ["OpenTelemetry:EnableOtlpExporter"] = "false",
                
                // Required database configuration (for Program.cs validation)
                ["Postgres:Host"] = "localhost",
                ["Postgres:Port"] = "5432",
                ["Postgres:Database"] = "test_db",
                ["Postgres:Username"] = "test",
                ["Postgres:Password"] = "test",
                
                // Required Keycloak configuration (for Program.cs validation)
                ["Keycloak:Authority"] = "http://localhost:8080/realms/test",
                ["Keycloak:Audience"] = "test-audience",
                ["Keycloak:MetadataAddress"] = "http://localhost:8080/realms/test/.well-known/openid_configuration",
                
                // Required Kafka configuration (for Program.cs validation). The hosted
                // consumer is removed below, so nothing connects - but the options are still
                // bound and validated at startup.
                ["Kafka:Address"] = "localhost:9092",
                ["Kafka:TokenEndpoint"] = "http://localhost:8080/realms/test/protocol/openid-connect/token",
                ["KEYCLOAK_CLIENT_ID"] = "app-map-viewer",
                ["KEYCLOAK_CLIENT_SECRET"] = "test",
            };
            
            config.AddInMemoryCollection(testConfig);
        });

        builder.ConfigureServices(services =>
        {
            // Remove the real database context
            services.RemoveAll<DbContextOptions<MapServiceDbContext>>();
            services.RemoveAll<MapServiceDbContext>();
            // Since EF Core 9, AddDbContext also registers its configuration callback separately;
            // without removing it the Npgsql setup (and the Postgres options validation) still runs.
            services.RemoveAll<IDbContextOptionsConfiguration<MapServiceDbContext>>();

            // Add in-memory database for testing
            services.AddDbContext<MapServiceDbContext>(options =>
            {
                options.UseInMemoryDatabase(_databaseName);
                options.EnableSensitiveDataLogging();
            });

            // Remove or mock problematic services for testing
            // Remove HostedServices that might interfere with testing
            var hostedServices = services.Where(s => s.ServiceType == typeof(IHostedService)).ToArray();
            foreach (var service in hostedServices)
            {
                services.Remove(service);
            }

            // Every request is signed in as a member of TestGroup, which may read the test buildings
            // (see ApiTestBase); the access catalog says which of their properties.
            services.AddAuthentication(o =>
                {
                    o.DefaultAuthenticateScheme = TestAuthenticationHandler.SchemeName;
                    o.DefaultChallengeScheme = TestAuthenticationHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(TestAuthenticationHandler.SchemeName, _ => { });
            services.RemoveAll<ICurrentUserGroups>();
            services.AddScoped<ICurrentUserGroups>(_ => new FixedUserGroups([TestGroup]));
            services.RemoveAll<IAccessCatalog>();
            services.AddSingleton(AccessCatalog);
            services.RemoveAll<IGraphProjectionProgress>();
            services.AddSingleton<IGraphProjectionProgress>(GraphProgress);

            // Reduce logging noise in tests
            services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Warning));
        });

        builder.UseEnvironment("Testing");
    }

    /// <summary>
    /// Clears all data from the database and optionally seeds new data.
    /// Called before each individual test via IAsyncLifetime to guarantee isolation.
    /// </summary>
    /// <summary>The group every test request is signed in with.</summary>
    public static readonly Guid TestGroup = new("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    /// <summary>The visible use cases; by default the one of the test buildings.</summary>
    public FakeGraphProjectionProgress GraphProgress { get; } = new(TestBuildings.UseCaseId);

    /// <summary>The rights on the properties of the test buildings; by default those a marker shows, a test may set others.</summary>
    public IAccessCatalog AccessCatalog { get; } = WithMarkerRights(Substitute.For<IAccessCatalog>());

    private static IAccessCatalog WithMarkerRights(IAccessCatalog catalog)
    {
        catalog
            .GetEffectiveRightsAsync(Arg.Any<Guid>(), Arg.Any<IEnumerable<Guid>>(), Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns(TestBuildings.MarkerRights);
        return catalog;
    }

    public void SeedDatabase(Action<MapServiceDbContext>? seedAction = null)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MapServiceDbContext>();

        // Wipe and recreate the in-memory database to guarantee a clean state per test.
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        // Apply custom seeding if provided
        seedAction?.Invoke(context);

        context.SaveChanges();
    }
}

/// <summary>The user's groups, fixed for the tests.</summary>
internal sealed class FixedUserGroups(IReadOnlyList<Guid> ids) : ICurrentUserGroups
{
    public Task<IReadOnlyList<Guid>> GetAsync(CancellationToken cancellationToken) => Task.FromResult(ids);
}
