// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Microsoft.AspNetCore.SignalR;

namespace Gaeco.MapViewer.Api.Hubs;

/// <summary>
/// Tells the open maps that the projection changed, so that they refetch the buildings they are
/// showing.
/// </summary>
/// <remarks>
/// The notification carries nothing but the use case a change belonged to. A map fetches its own
/// buildings over the API, for the viewport it is actually looking at - pushing the changed rows
/// down this connection would mean sending a client data it may not be allowed to read, and rows
/// it has no use for because they lie outside its viewport.
/// <para>
/// Unauthenticated, like the graph hub in the Instance Service. A browser cannot put headers on a
/// web socket handshake, so authenticating here would mean carrying a token in the URL; all that
/// would buy is hiding the fact that some use case changed, from someone who still cannot read a
/// single building without a token.
/// </para>
/// </remarks>
public class BuildingHub : Hub
{
    /// <summary>Client method invoked with the ID of the use case whose buildings changed.</summary>
    public const string BuildingsChangedEvent = "BuildingsChanged";

    /// <summary>The route the hub is served on.</summary>
    public const string Route = "/hubs/buildings";
}
