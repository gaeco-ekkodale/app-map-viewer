// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using System.ComponentModel.DataAnnotations;

namespace Gaeco.MapViewer.Api.Options;

/// <summary>
/// A portfolio: the class type of its nodes and the predicates that relate it to its buildings.
/// </summary>
public class PortfolioOptions
{
    /// <summary>
    /// The name of the configuration section for Portfolio settings.
    /// </summary>
    public const string SectionName = "Portfolio";

    /// <summary>
    /// Class type URI identifying portfolio nodes.
    /// </summary>
    [Required]
    public required string ClassType { get; set; }

    /// <summary>
    /// The predicates between a portfolio and its buildings, read in either direction.
    /// </summary>
    [Required]
    public required List<string> BuildingRelations { get; set; }
}
