// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

namespace Gaeco.MapViewer.Domain.Tests.Shared;

/// <summary>
/// Lightweight test context for domain tests. 
/// Provides common test setup without external dependencies.
/// </summary>
public class DomainTestContext
{
    /// <summary>
    /// Creates a test context for domain-only testing.
    /// No database or external dependencies - pure domain logic testing.
    /// </summary>
    public static DomainTestContext Create()
    {
        return new DomainTestContext();
    }

    /// <summary>
    /// Test execution start time for consistent time-based testing.
    /// </summary>
    public DateTime TestStartTime { get; } = DateTime.UtcNow;

    /// <summary>
    /// Gets a consistent test time offset for testing time-dependent behavior.
    /// </summary>
    public DateTime GetTestTime(TimeSpan offset = default) => TestStartTime.Add(offset);

    /// <summary>
    /// Provides a predictable random seed for deterministic testing.
    /// </summary>
    public Random CreateSeededRandom(int seed = 42) => new Random(seed);
}