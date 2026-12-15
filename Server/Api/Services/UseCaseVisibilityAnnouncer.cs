// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.Utilities;
using Gaeco.Graph.Projection;

namespace Gaeco.MapViewer.Api.Services;

/// <summary>
/// Announces a use case as changed when it is hidden or visible again, so the maps refetch: a hidden
/// use case keeps its markers in the table, but <see cref="IVisibleBuildings"/> no longer serves them.
/// </summary>
public sealed class UseCaseVisibilityAnnouncer(
    IGraphProjectionProgress progress,
    IBuildingChangeNotifier changes) : IHostedService
{
    private readonly Lock _lock = new();
    private HashSet<Guid> _visible = [];

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken)
    {
        progress.Changed += OnChanged;
        OnChanged(null, EventArgs.Empty);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken)
    {
        progress.Changed -= OnChanged;
        return Task.CompletedTask;
    }

    private void OnChanged(object? sender, EventArgs e)
    {
        var current = progress.Current.UseCases.ToHashSet();
        lock (_lock)
        {
            foreach (var useCase in current.Except(_visible).Concat(_visible.Except(current)))
                changes.NotifyChanged(useCase.ToString());
            _visible = current;
        }
    }
}
