// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

namespace Gaeco.MapViewer.Api.DTOs;

/// <summary>
/// How far the service is behind one stream it reads, as the progress hub sends it.
/// </summary>
/// <param name="Source">The stream: <c>buildings</c> or <c>rights</c>.</param>
/// <param name="Pending">Messages not applied yet; 0 when caught up.</param>
/// <param name="Applied">The saved read position, which moves whenever the projection applied something.</param>
/// <param name="SubjectId">What the stream works on; none for the projections.</param>
/// <param name="Retrying">True while the projection keeps failing and restarts.</param>
/// <param name="Rereading">True while the projection reads a topic again from its start.</param>
public sealed record ConsumptionProgressDTO(
    string Source, long Pending, long Applied, string? SubjectId, bool Retrying, bool Rereading);
