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
using System.ComponentModel.DataAnnotations.Schema;

namespace Gaeco.MapViewer.Domain.Models;

/// <summary>
/// A building as the map needs it in one use case: where it is, what to call it and which address
/// places it.
/// </summary>
/// <remarks>
/// Derived from the graph projection of the use case (a building node, a connecting relation and an
/// address node with coordinates) in the projection's transaction. Nothing edits it through the API,
/// so it is rebuilt with the projection. The popup values are read from the graph projection itself.
/// The properties the values were read from decide, by the user's rights on them, which of them a
/// user sees.
/// </remarks>
[Table("buildinglocation")]
public class BuildingLocation
{
    /// <summary>The column length of <see cref="Name"/> and <see cref="Type"/>.</summary>
    public const int TextMaxLength = 150;

    /// <summary>The use case whose state topic the building comes from.</summary>
    [Column("use_case_id")]
    public required Guid UseCaseId { get; init; }

    /// <summary>The building's node id.</summary>
    [Required]
    [Column("id")]
    public required string Id { get; init; }

    /// <summary>The classification of the building node, e.g. <c>https://ibpdi.org/ontology/2.0/Building</c>.</summary>
    [Required]
    [Column("classification_identifier")]
    public required string ClassificationIdentifier { get; set; }

    /// <summary>The name to label the marker with.</summary>
    [Required]
    [MaxLength(TextMaxLength)]
    [Column("name")]
    public required string Name { get; set; }

    /// <summary>Latitude of the building's address.</summary>
    [Column("latitude")]
    public required double Latitude { get; set; }

    /// <summary>Longitude of the building's address.</summary>
    [Column("longitude")]
    public required double Longitude { get; set; }

    /// <summary>The marker type to draw on the map.</summary>
    [Required]
    [MaxLength(TextMaxLength)]
    [Column("type")]
    public required string Type { get; set; }

    /// <summary>Free text shown in the marker's popup. Empty when nothing supplied one.</summary>
    [Required]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>The node id of the address that places this building.</summary>
    [Required]
    [Column("address_id")]
    public required string AddressId { get; set; }

    /// <summary>The classification of that address node.</summary>
    [Required]
    [Column("address_classification_identifier")]
    public required string AddressClassificationIdentifier { get; set; }

    /// <summary>
    /// The property <see cref="Name"/> was read from, of the building or, with
    /// <see cref="NameFromAddress"/>, of the address. Null when nothing supplied a name.
    /// </summary>
    [Column("name_property")]
    public string? NameProperty { get; set; }

    /// <summary>Whether <see cref="NameProperty"/> is a property of the address rather than of the building.</summary>
    [Column("name_from_address")]
    public bool NameFromAddress { get; set; }

    /// <summary>The building property <see cref="Type"/> was read from; null when nothing supplied one.</summary>
    [Column("type_property")]
    public string? TypeProperty { get; set; }

    /// <summary>The building property <see cref="Description"/> was read from; null when nothing supplied one.</summary>
    [Column("description_property")]
    public string? DescriptionProperty { get; set; }

    /// <summary>The address property <see cref="Latitude"/> was read from.</summary>
    [Required]
    [Column("latitude_property")]
    public required string LatitudeProperty { get; set; }

    /// <summary>The address property <see cref="Longitude"/> was read from.</summary>
    [Required]
    [Column("longitude_property")]
    public required string LongitudeProperty { get; set; }

    /// <summary>When this row was last derived.</summary>
    [Required]
    [Column("updated_at")]
    public required DateTimeOffset UpdatedAt { get; set; }
}
