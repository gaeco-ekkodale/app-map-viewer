// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gaeco.MapViewer.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Gaeco.MapViewer.Infrastructure.Tests.Shared.Ef;

namespace Gaeco.MapViewer.Infrastructure.Tests.Shared;

/// <summary>
/// Provides a reusable integration-test context with DI, logging, configuration, and EF helpers.
/// </summary>
public abstract class TestContextBase : IAsyncDisposable, IDisposable
{
    private readonly ConcurrentBag<IDisposable> _disposables = new();
    private readonly ConcurrentBag<IAsyncDisposable> _asyncDisposables = new();
    private readonly Lazy<ServiceProvider> _serviceProvider;
    private bool _disposed;

    protected TestContextBase()
    {
        _serviceProvider = new Lazy<ServiceProvider>(CreateServiceProvider, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    protected IConfiguration ConfigurationStub => ServiceProvider.GetRequiredService<IConfiguration>();

    protected ILoggerFactory LoggerFactory => ServiceProvider.GetRequiredService<ILoggerFactory>();

    protected InMemoryDbContextFactory DbContextFactory => ServiceProvider.GetRequiredService<InMemoryDbContextFactory>();

    protected ServiceProvider ServiceProvider => _serviceProvider.Value;

    /// <summary>
    /// Creates an isolated <see cref="MapServiceDbContext"/> instance for the calling test.
    /// </summary>
    protected MapServiceDbContext CreateContext(string? databaseName = null)
    {
        var context = DbContextFactory.CreateDbContext(databaseName);
        _asyncDisposables.Add(context);
        return context;
    }

    private ServiceProvider CreateServiceProvider()
    {
        var services = new ServiceCollection();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();

        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();

        services.AddSingleton<InMemoryDbContextFactory>();

        return services.BuildServiceProvider();
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || _disposed)
        {
            return;
        }

        while (_asyncDisposables.TryTake(out var asyncDisposable))
        {
            asyncDisposable.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }

        while (_disposables.TryTake(out var disposable))
        {
            disposable.Dispose();
        }

        if (_serviceProvider.IsValueCreated)
        {
            ServiceProvider.Dispose();
        }

        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        Dispose(true);
        await Task.CompletedTask;
    }
}