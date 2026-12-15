// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using System.Threading.Channels;

namespace Gaeco.MapViewer.Api.Utilities;

/// <summary>
/// Announces that the projection changed, so that the open maps refetch their buildings.
/// </summary>
public interface IBuildingChangeNotifier
{
    /// <summary>
    /// Queues a notification for one use case. Does not block and sends nothing itself, so a
    /// failing notification can never fail the projection write that caused it. Empty IDs are
    /// ignored.
    /// </summary>
    /// <param name="useCaseId">The use case whose buildings changed.</param>
    void NotifyChanged(string? useCaseId);
}

/// <summary>
/// Unbounded in-memory queue of use case IDs whose maps are waiting to be told.
/// </summary>
/// <remarks>
/// A singleton, drained by <see cref="Services.BuildingChangeBroadcastWorker"/>. The queue is the
/// point: the consumer applies one entity per message, and an import is thousands of them. Sending
/// from the apply path would put a web socket round trip inside the Kafka consume loop, and would
/// let a slow client hold up the projection.
/// <para/>
/// Queued notifications only live in memory. A restart drops them, which costs the connected maps
/// one refresh - they catch up on the next change, or when the viewport moves.
/// </remarks>
public class BuildingChangeNotifier : IBuildingChangeNotifier
{
    private readonly Channel<string> _queue = Channel.CreateUnbounded<string>(
        new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false,
        });

    /// <summary>The reader side of the queue, consumed by the background worker.</summary>
    public ChannelReader<string> Reader => _queue.Reader;

    /// <inheritdoc />
    public void NotifyChanged(string? useCaseId)
    {
        if (string.IsNullOrEmpty(useCaseId))
            return;

        _queue.Writer.TryWrite(useCaseId);
    }
}
