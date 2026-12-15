// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

namespace Gaeco.MapViewer.Api.Options;

/// <summary>
/// Maps relation names (e.g. <c>Address-Building</c>) to their ontology predicate URI.
/// Every entry is treated as a relation that connects building and address nodes, used to
/// pair them when decoding a graph.
/// </summary>
public class RelationsOptions : Dictionary<string, string>
{
    /// <summary>
    /// The name of the configuration section for Relations settings.
    /// </summary>
    public const string SectionName = "Relations";
}
