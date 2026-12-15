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

namespace Gaeco.MapViewer.Api.Endpoints.RequestValidators;

/// <summary>
/// Represents the result of a bounds query parameter validation.
/// </summary>
public record BoundsValidationResult(List<string> Missing, List<string> Invalid)
{
    public bool IsValid => Missing.Count == 0 && Invalid.Count == 0;
}

/// <summary>
/// Provides validation logic for bounding box query parameters.
/// </summary>
public static class BoundsRequestValidator
{
    /// <summary>
    /// Validates the presence and numeric values of the bounding box query parameters.
    /// </summary>
    /// <param name="query">The query string collection from the HTTP request.</param>
    /// <returns>A <see cref="BoundsValidationResult"/> describing any missing or invalid parameters.</returns>
    public static BoundsValidationResult Validate(IQueryCollection query)
    {
        var missing = new List<string>();
        var invalid = new List<string>();

        foreach (var key in new[] { "North", "South", "West", "East" })
        {
            if (!query.ContainsKey(key) || string.IsNullOrWhiteSpace(query[key].ToString()))
            {
                missing.Add(key);
                continue;
            }

            var raw = query[key].ToString().Replace(',', '.');
            if (!double.TryParse(raw, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out _))
            {
                invalid.Add(key);
            }
        }

        return new BoundsValidationResult(missing, invalid);
    }
}
