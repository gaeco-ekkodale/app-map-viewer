// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using System.Globalization;

namespace Gaeco.MapViewer.Api.Helpers;

/// <summary>
/// Stateless helpers for pulling the values the map needs out of a node's property bag.
/// </summary>
/// <remarks>
/// The property candidates are passed in by the caller (from <c>GuidelineOptions</c>), so this
/// class holds no configuration state and can be tested without any.
/// <para/>
/// What it no longer does is pair buildings with addresses. That used to happen here because a
/// whole subgraph arrived in one message and could be read in one go; now the pieces arrive
/// separately and the pairing is a question about stored state, which is the projection's job.
/// </remarks>
public static class NodePropertyDecoder
{
    /// <summary>
    /// Reads the coordinates out of an address node's values.
    /// </summary>
    /// <param name="properties">The address node's property values.</param>
    /// <param name="latitudeCandidates">Property candidates holding the latitude.</param>
    /// <param name="longitudeCandidates">Property candidates holding the longitude.</param>
    /// <returns>
    /// A two-element array <c>[latitude, longitude]</c>, or an empty array when either value is
    /// missing or is not a number.
    /// </returns>
    /// <remarks>
    /// Parsed with the invariant culture: the values arrive as the strings the source file held,
    /// and the producers write them with a dot.
    /// </remarks>
    public static double[] ReadCoordinates(
        IReadOnlyDictionary<string, string>? properties,
        IEnumerable<string> latitudeCandidates,
        IEnumerable<string> longitudeCandidates)
    {
        if (properties is not { Count: > 0 })
            return [];

        var latitudeText = FindFirstValue(properties, latitudeCandidates);
        var longitudeText = FindFirstValue(properties, longitudeCandidates);

        if (latitudeText is null || longitudeText is null)
            return [];

        const NumberStyles Styles = NumberStyles.Float | NumberStyles.AllowThousands;

        // TryParse also accepts "NaN" and "Infinity", and a number is not yet a place on earth.
        return double.TryParse(latitudeText, Styles, CultureInfo.InvariantCulture, out var latitude) &&
               double.TryParse(longitudeText, Styles, CultureInfo.InvariantCulture, out var longitude) &&
               double.IsFinite(latitude) && double.IsFinite(longitude) &&
               latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180
            ? [latitude, longitude]
            : [];
    }

    /// <summary>
    /// Returns the value of the first matching property, or <see langword="null"/> when none of
    /// the candidates is present.
    /// </summary>
    /// <param name="properties">A node's property values, keyed by property identifier.</param>
    /// <param name="candidates">
    /// The property identifiers to try, in order. A candidate may also be given as the bare last
    /// segment of an identifier.
    /// </param>
    /// <remarks>
    /// The bare-segment form is what makes the configuration usable at all. A property's
    /// identifier is namespaced by its classification only while that classification is its only
    /// user - <c>.../Address/StreetName</c>, but plain <c>.../Country</c> for a property several
    /// classifications share - so a configuration of full identifiers would silently stop
    /// matching the day a property is shared with a second classification. Configuring
    /// <c>Country</c> matches either shape.
    /// <para/>
    /// Blank values are skipped, so an empty cell in the source file falls through to the next
    /// candidate instead of winning.
    /// </remarks>
    public static string? FindFirstValue(IReadOnlyDictionary<string, string> properties, IEnumerable<string> candidates) =>
        FindFirst(properties, candidates)?.Value;

    /// <summary>
    /// Like <see cref="FindFirstValue"/>, with the identifier of the property the value was read
    /// from.
    /// </summary>
    public static (string Identifier, string Value)? FindFirst(
        IReadOnlyDictionary<string, string> properties, IEnumerable<string> candidates)
    {
        if (properties is not { Count: > 0 } || candidates is null)
            return null;

        foreach (var candidate in candidates)
        {
            if (string.IsNullOrWhiteSpace(candidate))
                continue;

            if (properties.TryGetValue(candidate, out var exact) && !string.IsNullOrWhiteSpace(exact))
                return (candidate, exact.Trim());

            foreach (var (identifier, value) in properties)
            {
                if (!string.IsNullOrWhiteSpace(value) &&
                    LastSegmentOf(identifier).Equals(candidate, StringComparison.OrdinalIgnoreCase))
                {
                    return (identifier, value.Trim());
                }
            }
        }

        return null;
    }

    /// <summary>
    /// The part of a property identifier after its last <c>/</c>, or the whole string when it has
    /// none.
    /// </summary>
    public static string LastSegmentOf(string identifier)
    {
        if (string.IsNullOrEmpty(identifier))
            return string.Empty;

        var lastSeparator = identifier.LastIndexOf('/');
        return lastSeparator < 0 ? identifier : identifier[(lastSeparator + 1)..];
    }
}
