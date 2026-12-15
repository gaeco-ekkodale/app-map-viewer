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
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Gaeco.MapViewer.Infrastructure;
using Gaeco.MapViewer.Api.Extensions.ServiceExtensions;
using Shouldly;
using Gaeco.MapViewer.Api.Options;

namespace Gaeco.MapViewer.Infrastructure.Tests.Unit.Extensions;

public class DataAccessExtensionsTests
{
    [Fact]
    public void AddPostgres_ShouldRegisterDbContextAsScoped()
    {
        // Arrange
        var services = new ServiceCollection();
        services.Configure<PostgresOptions>(options =>
        {
            options.Host = "localhost";
            options.Port = 5432;
            options.Name = "testdb";
            options.User = "testuser";
            options.Password = "testpass";
        });

        // Act
        services.AddPostgres();
        
        // Assert
        var serviceProvider = services.BuildServiceProvider();
        
        // Within the same scope, should be same instance
        using var scope1 = serviceProvider.CreateScope();
        using var scope2 = serviceProvider.CreateScope();
        
        var scopedContext1a = scope1.ServiceProvider.GetRequiredService<MapServiceDbContext>();
        var scopedContext1b = scope1.ServiceProvider.GetRequiredService<MapServiceDbContext>();
        var scopedContext2 = scope2.ServiceProvider.GetRequiredService<MapServiceDbContext>();
        
        scopedContext1a.ShouldBeSameAs(scopedContext1b);
        scopedContext1a.ShouldNotBeSameAs(scopedContext2);
    }

    [Fact]
    public void AddPostgres_ShouldConfigureConnectionStringFromOptions()
    {
        // Arrange
        var services = new ServiceCollection();
        services.Configure<PostgresOptions>(options =>
        {
            options.Host = "test-host";
            options.Port = 9876;
            options.Name = "test-database";
            options.User = "test-user";
            options.Password = "test-password";
        });

        // Act
        services.AddPostgres();
        
        // Assert
        var serviceProvider = services.BuildServiceProvider();
        var dbContext = serviceProvider.GetRequiredService<MapServiceDbContext>();
        
        var connectionString = dbContext.Database.GetConnectionString();
        connectionString.ShouldNotBeNull();
        connectionString.ShouldContain("Host=test-host");
        connectionString.ShouldContain("Port=9876");
        connectionString.ShouldContain("Database=test-database");
        connectionString.ShouldContain("Username=test-user");
        connectionString.ShouldContain("Password=test-password");
    }

    [Fact]
    public void AddPostgres_ShouldThrowWhenPostgresOptionsNotConfigured()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var serviceProvider = services.BuildServiceProvider();

        // Assert
        Should.Throw<InvalidOperationException>(() =>
            serviceProvider.GetRequiredService<MapServiceDbContext>());
    }

    [Fact]
    public void AddPostgres_ShouldRegisterDbContextService()
    {
        // Arrange
        var services = new ServiceCollection();
        services.Configure<PostgresOptions>(options =>
        {
            options.Host = "localhost";
            options.Port = 5432;
            options.Name = "testdb";
            options.User = "testuser";
            options.Password = "testpass";
        });

        // Act
        services.AddPostgres();
        
        // Assert
        var serviceProvider = services.BuildServiceProvider();
        var dbContext = serviceProvider.GetService<MapServiceDbContext>();
        
        dbContext.ShouldNotBeNull();
        dbContext.ShouldBeOfType<MapServiceDbContext>();
    }

    [Fact]
    public void AddPostgres_ShouldConfigureDbContextWithNpgsqlProvider()
    {
        // Arrange
        var services = new ServiceCollection();
        services.Configure<PostgresOptions>(options =>
        {
            options.Host = "localhost";
            options.Port = 5432;
            options.Name = "testdb";
            options.User = "testuser";
            options.Password = "testpass";
        });

        // Act
        services.AddPostgres();
        
        // Assert
        var serviceProvider = services.BuildServiceProvider();
        var dbContext = serviceProvider.GetRequiredService<MapServiceDbContext>();
        
        var providerName = dbContext.Database.ProviderName;
        providerName.ShouldNotBeNull();
        providerName.ShouldContain("Npgsql");
    }
}