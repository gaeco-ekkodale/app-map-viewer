// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Gaeco.MapViewer.Infrastructure;
using Gaeco.MapViewer.Api.Extensions.ServiceExtensions;
using Shouldly;
using Gaeco.MapViewer.Infrastructure.Tests.Shared;
using Gaeco.MapViewer.Api.Options;

namespace Gaeco.MapViewer.Infrastructure.Tests.Integration.Configuration;

public class DbContextConfigurationTests : TestContextBase
{
    [Fact]
    public void ResolveConnectionString_ShouldUsePostgresOptionsFromConfiguration()
    {
        // Arrange
        var configData = new Dictionary<string, string?>
        {
            ["Database:Host"] = "config-host",
            ["Database:Port"] = "1234",
            ["Database:Name"] = "config-database",
            ["Database:User"] = "config-user",
            ["Database:Password"] = "config-password"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.Configure<PostgresOptions>(configuration.GetSection(PostgresOptions.Postgres));
        services.AddPostgres();

        // Act
        var serviceProvider = services.BuildServiceProvider();
        var dbContext = serviceProvider.GetRequiredService<MapServiceDbContext>();
        var connectionString = dbContext.Database.GetConnectionString();

        // Assert
        connectionString.ShouldNotBeNull();
        connectionString.ShouldContain("Host=config-host");
        connectionString.ShouldContain("Port=1234");
        connectionString.ShouldContain("Database=config-database");
        connectionString.ShouldContain("Username=config-user");
        connectionString.ShouldContain("Password=config-password");
    }

    [Fact]
    public void ConfigurationBinding_ShouldMapToPostgresOptionsCorrectly()
    {
        // Arrange
        var configData = new Dictionary<string, string?>
        {
            ["Database:Host"] = "test-server.com",
            ["Database:Port"] = "5555",
            ["Database:Name"] = "my-test-db",
            ["Database:User"] = "admin-user",
            ["Database:Password"] = "secure-password"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();

        var services = new ServiceCollection();
        services.Configure<PostgresOptions>(configuration.GetSection(PostgresOptions.Postgres));

        // Act
        var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<PostgresOptions>>().Value;

        // Assert
        options.Host.ShouldBe("test-server.com");
        options.Port.ShouldBe(5555);
        options.Name.ShouldBe("my-test-db");
        options.User.ShouldBe("admin-user");
        options.Password.ShouldBe("secure-password");
    }

    [Fact]
    public void PostgresOptions_ShouldUseDefaultValuesWhenNotConfigured()
    {
        // Arrange
        var emptyConfig = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        services.Configure<PostgresOptions>(emptyConfig.GetSection(PostgresOptions.Postgres));

        // Act
        var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<PostgresOptions>>().Value;

        // Assert
        options.Host.ShouldBe("localhost");
        options.Port.ShouldBe(5432);
        options.Name.ShouldBe("postgres");
        options.User.ShouldBe(string.Empty);
        options.Password.ShouldBe(string.Empty);
    }

    [Fact]
    public void ConfigurationBinding_ShouldHandlePartialConfiguration()
    {
        // Arrange - Only configure some values
        var configData = new Dictionary<string, string?>
        {
            ["Database:Host"] = "partial-host",
            ["Database:Name"] = "partial-db"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();

        var services = new ServiceCollection();
        services.Configure<PostgresOptions>(configuration.GetSection(PostgresOptions.Postgres));

        // Act
        var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<PostgresOptions>>().Value;

        // Assert
        options.Host.ShouldBe("partial-host");
        options.Name.ShouldBe("partial-db");
        options.Port.ShouldBe(5432);
        options.User.ShouldBe(string.Empty);
        options.Password.ShouldBe(string.Empty);
    }

    [Fact]
    public void ConfigurationBinding_ShouldHandleEdgeCasePortValues()
    {
        // Arrange
        var configData = new Dictionary<string, string?>
        {
            ["Database:Host"] = "localhost",
            ["Database:Port"] = "1",
            ["Database:Name"] = "testdb",
            ["Database:User"] = "testuser",
            ["Database:Password"] = "testpass"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();

        var services = new ServiceCollection();
        services.Configure<PostgresOptions>(configuration.GetSection(PostgresOptions.Postgres));

        // Act
        var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<PostgresOptions>>().Value;

        // Assert
        options.Port.ShouldBe(1);
        
        var maxPortConfig = new Dictionary<string, string?>
        {
            ["Database:Port"] = "65535"
        };
        
        var maxConfiguration = new ConfigurationBuilder()
            .AddInMemoryCollection(maxPortConfig)
            .Build();
            
        services = new ServiceCollection();
        services.Configure<PostgresOptions>(maxConfiguration.GetSection(PostgresOptions.Postgres));
        serviceProvider = services.BuildServiceProvider();
        options = serviceProvider.GetRequiredService<IOptions<PostgresOptions>>().Value;
        
        options.Port.ShouldBe(65535);
    }
}