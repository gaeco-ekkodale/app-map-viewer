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
using Gaeco.MapViewer.Api.Extensions.ServiceExtensions;
using Gaeco.MapViewer.Api.Options;

namespace Gaeco.MapViewer.Infrastructure.Tests.Shared.Helpers;

/// <summary>
/// Factory for creating PostgresOptions instances for testing purposes.
/// Provides convenient builders for various test scenarios.
/// </summary>
public static class PostgresOptionsBuilder
{
    /// <summary>
    /// Creates a default PostgresOptions instance with test-friendly defaults.
    /// </summary>
    public static PostgresOptions Default()
    {
        return new PostgresOptions
        {
            Host = "localhost",
            Port = 5432,
            Name = "test_db",
            User = "testuser",
            Password = "testpass"
        };
    }

    /// <summary>
    /// Creates a PostgresOptions instance with custom values.
    /// </summary>
    public static PostgresOptions WithValues(
        string host = "localhost",
        int port = 5432,
        string name = "test_db",
        string user = "testuser",
        string password = "testpass")
    {
        return new PostgresOptions
        {
            Host = host,
            Port = port,
            Name = name,
            User = user,
            Password = password
        };
    }

    /// <summary>
    /// Creates a minimal PostgresOptions instance with only required fields.
    /// </summary>
    public static PostgresOptions Minimal()
    {
        return new PostgresOptions
        {
            Host = "localhost",
            Port = 5432,
            Name = "minimal_db",
            User = "user",
            Password = "pass"
        };
    }

    /// <summary>
    /// Creates a PostgresOptions instance configured for edge case testing.
    /// </summary>
    public static PostgresOptions EdgeCase()
    {
        return new PostgresOptions
        {
            Host = "edge-case-host.example.com",
            Port = 65535,
            Name = "edge_case_database_with_long_name",
            User = "edge_case_user",
            Password = "complex_edge_case_password_123!"
        };
    }
}

/// <summary>
/// Factory for creating pre-configured ServiceCollection instances for testing.
/// Reduces boilerplate in test setup.
/// </summary>
public static class ServiceCollectionFactory
{
    /// <summary>
    /// Creates a ServiceCollection with basic infrastructure dependencies configured.
    /// </summary>
    public static ServiceCollection CreateWithInfrastructure()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        return services;
    }

    /// <summary>
    /// Creates a ServiceCollection with PostgresOptions configured.
    /// </summary>
    public static ServiceCollection CreateWithPostgresOptions(PostgresOptions options)
    {
        var services = CreateWithInfrastructure();
        services.Configure<PostgresOptions>(opts =>
        {
            opts.Host = options.Host;
            opts.Port = options.Port;
            opts.Name = options.Name;
            opts.User = options.User;
            opts.Password = options.Password;
        });
        return services;
    }

    /// <summary>
    /// Creates a ServiceCollection with default PostgresOptions and DataAccess configured.
    /// </summary>
    public static ServiceCollection CreateWithDataAccess()
    {
        var services = CreateWithPostgresOptions(PostgresOptionsBuilder.Default());
        services.AddPostgres();
        return services;
    }
}