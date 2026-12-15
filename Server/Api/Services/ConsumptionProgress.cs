// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.DTOs;
using Gaeco.Access.Projection;
using Gaeco.Graph.Projection;

namespace Gaeco.MapViewer.Api.Services;

/// <summary>The progress of the projections the map reads, one stream each.</summary>
public class ConsumptionProgress(
    IGraphProjectionProgress graph,
    IAccessProjectionProgress access)
{
    /// <summary>
    /// Raised after a stream changed, on the thread that changed it: a handler returns at once and does
    /// not throw.
    /// </summary>
    public event EventHandler? Changed
    {
        add
        {
            graph.Changed += value;
            access.Changed += value;
        }
        remove
        {
            graph.Changed -= value;
            access.Changed -= value;
        }
    }

    /// <summary>The current state of each stream.</summary>
    public IReadOnlyList<ConsumptionProgressDTO> Snapshot()
    {
        var buildings = graph.Current;
        var rights = access.Current;
        return
        [
            new("buildings", buildings.Pending, buildings.Topics.Values.Sum(t => t.Position), null,
                buildings.LastError is not null, buildings.Rebuilding),
            new("rights", rights.Pending, rights.Topics.Values.Sum(t => t.Position), null,
                rights.LastError is not null, rights.Rebuilding),
        ];
    }
}
