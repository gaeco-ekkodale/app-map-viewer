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
/// Provides the guideline-driven configuration used to recognise building/address nodes in an
/// incoming graph. Each classification carries its class type URI and the property-name
/// candidates for the values the Map Service needs.
/// </summary>
public class GuidelineOptions
{
    /// <summary>
    /// The name of the configuration section for Guideline settings.
    /// </summary>
    public const string SectionName = "Guideline";

    /// <summary>
    /// Gets or sets the classifications (Building, Address) recognised by the Map Service.
    /// </summary>
    [Required]
    public required GuidelineClassificationsOptions Classifications { get; set; }
}

/// <summary>
/// Holds the recognised classifications.
/// </summary>
public class GuidelineClassificationsOptions
{
    /// <summary>
    /// The Building classification.
    /// </summary>
    [Required]
    public required ClassificationOptions Building { get; set; }

    /// <summary>
    /// The Address classification.
    /// </summary>
    [Required]
    public required ClassificationOptions Address { get; set; }
}

/// <summary>
/// A single classification: its class type URI plus the property candidates, keyed by logical
/// property (e.g. <c>Name</c>, <c>Latitude</c>). Each value lists the candidates to try, in
/// order, against a node's <c>Properties</c>.
/// </summary>
/// <remarks>
/// A candidate may be a full property identifier or just its last segment. The bare form is the
/// usable one: an identifier is namespaced by its classification only while that classification
/// is its only user - <c>.../Address/StreetName</c>, but plain <c>.../Country</c> once a property
/// is shared - so a configuration of full identifiers would silently stop matching the day a
/// property gains a second user.
/// </remarks>
public class ClassificationOptions
{
    /// <summary>
    /// Class type URI identifying nodes of this classification, matched against a node's
    /// <c>ClassificationIdentifier</c>.
    /// </summary>
    [Required]
    public required string ClassType { get; set; }

    /// <summary>
    /// Property candidates keyed by logical property.
    /// </summary>
    [Required]
    public required Dictionary<string, List<string>> Properties { get; set; }
}
