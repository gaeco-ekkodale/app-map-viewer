// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.Hubs;
using Gaeco.MapViewer.Api.Utilities;
using Microsoft.AspNetCore.SignalR;

namespace Gaeco.MapViewer.Api.Services;

/// <summary>
/// Sends the queued change notifications, outside of the consume path.
/// </summary>
/// <remarks>
/// Queued IDs are collected over a fixed window, so a use case is announced once per window
/// however many buildings were written in it. Without that, an import - which arrives as one event
/// per node and per relation - would make every open map refetch its viewport hundreds of times
/// while the import is still running.
/// </remarks>
public class BuildingChangeBroadcastWorker(
    BuildingChangeNotifier notifier,
    IHubContext<BuildingHub> hub,
    ILogger<BuildingChangeBroadcastWorker> logger) : BackgroundService
{
    /// <summary>
    /// How long changes are collected before the maps are told once, and with that the worst case
    /// delay until an import shows up on someone else's screen.
    /// </summary>
    /// <remarks>
    /// A second is short enough to feel immediate next to the fetch that follows it, and long
    /// enough to fold a bulk import into a handful of announcements.
    /// </remarks>
    public static readonly TimeSpan BroadcastWindow = TimeSpan.FromSeconds(1);

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "Building change broadcast worker started, collecting changes for {WindowMs}ms.",
            BroadcastWindow.TotalMilliseconds);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var first = await notifier.Reader.ReadAsync(stoppingToken);
                var useCaseIds = await CollectWindow(first, stoppingToken);

                await Broadcast(useCaseIds, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Shutdown.
        }

        logger.LogInformation("Building change broadcast worker stopped.");
    }

    /// <summary>
    /// Collects the use case IDs queued within one window of the first one.
    /// </summary>
    /// <remarks>
    /// A fixed window rather than a delay that restarts on every change: a use case being written
    /// to continuously would otherwise keep postponing its own announcement, which is exactly the
    /// case where somebody is sitting in front of the map waiting to see something.
    /// </remarks>
    private async Task<HashSet<string>> CollectWindow(string first, CancellationToken stoppingToken)
    {
        var useCaseIds = new HashSet<string>(StringComparer.Ordinal) { first };

        await Task.Delay(BroadcastWindow, stoppingToken);

        while (notifier.Reader.TryRead(out var useCaseId))
            useCaseIds.Add(useCaseId);

        return useCaseIds;
    }

    /// <summary>
    /// Tells every connected map about each collected use case.
    /// </summary>
    /// <remarks>
    /// To all clients rather than to a group per use case. The service already decides which use
    /// cases it holds at all, so every map connected to it shows the same set and a client has no
    /// use case of its own to subscribe to. The ID travels in the payload anyway, so a map that
    /// later shows several can tell them apart without changing this contract.
    /// <para/>
    /// A failed announcement is logged and dropped: it costs those maps one refresh, and the next
    /// change announces the use case again.
    /// </remarks>
    private async Task Broadcast(HashSet<string> useCaseIds, CancellationToken stoppingToken)
    {
        foreach (var useCaseId in useCaseIds)
        {
            if (stoppingToken.IsCancellationRequested)
                return;

            try
            {
                await hub.Clients.All.SendAsync(BuildingHub.BuildingsChangedEvent, useCaseId, stoppingToken);
                logger.LogDebug("Announced changed buildings of use case {UseCaseId}.", useCaseId);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to announce changes of use case {UseCaseId}.", useCaseId);
            }
        }
    }
}
