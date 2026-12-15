// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.Services;
using Microsoft.AspNetCore.SignalR;

namespace Gaeco.MapViewer.Api.Hubs;

/// <summary>
/// Tells the clients how far the projections are behind, so that they can show that data is still
/// arriving. Anonymous: it carries counts only.
/// </summary>
public class ProgressHub(ConsumptionProgress progress) : Hub
{
    /// <summary>Client method invoked with the <see cref="DTOs.ConsumptionProgressDTO"/> of every stream.</summary>
    public const string ProgressChangedEvent = "ProgressChanged";

    /// <summary>The route the hub is served on.</summary>
    public const string Route = "/hubs/progress";

    /// <summary>Sends the current state to a new client, which otherwise waits for the next change.</summary>
    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync(ProgressChangedEvent, progress.Snapshot());
        await base.OnConnectedAsync();
    }
}
