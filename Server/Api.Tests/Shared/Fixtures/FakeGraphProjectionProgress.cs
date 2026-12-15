// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.Graph.Contracts;
using Gaeco.Graph.Projection;

namespace Gaeco.MapViewer.Api.Tests.Shared.Fixtures;

/// <summary>A caught-up progress whose visible use cases a test sets.</summary>
public sealed class FakeGraphProjectionProgress(params Guid[] useCases) : IGraphProjectionProgress
{
    public GraphProjectionProgress Current { get; private set; } = Assigned(useCases);

    public event EventHandler? Changed;

    /// <summary>Makes exactly these use cases visible and raises <see cref="Changed"/>.</summary>
    public void Show(params Guid[] useCases)
    {
        Current = Assigned(useCases);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private static GraphProjectionProgress Assigned(IEnumerable<Guid> useCases) => new()
    {
        Listed = true,
        Topics = useCases.ToDictionary(GraphTopics.Current, _ => new GraphTopicProgress { CaughtUp = true }),
    };
}
