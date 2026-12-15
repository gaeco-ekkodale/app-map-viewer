// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

namespace Gaeco.MapViewer.Api.Tests.Shared.Helpers;

/// <summary>
/// Named geographic coordinate constants for use across Api.Tests.
/// Centralises coordinate literals so that all tests reference the same
/// single definition rather than scattering magic numbers throughout the project.
/// </summary>
public static class TestCoordinates
{
    /// <summary>Berlin city centre — default test location used across multiple tests.</summary>
    public const double BerlinLat = 52.5200;
    public const double BerlinLon = 13.4050;

    /// <summary>Paris city centre — used in DTO serialisation tests.</summary>
    public const double ParisLat = 48.8566;
    public const double ParisLon = 2.3522;

    /// <summary>Eiffel Tower — used as the seeded location in full-building endpoint tests.</summary>
    public const double EiffelTowerLat = 48.8584;
    public const double EiffelTowerLon = 2.2945;
}
