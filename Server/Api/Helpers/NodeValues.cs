// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using System.Text.Json;

namespace Gaeco.MapViewer.Api.Helpers;

/// <summary>Reads the <c>Values</c> of a projected node (a JSON object of strings).</summary>
public static class NodeValues
{
    /// <summary>The values a node carries; explicitly empty ones (<c>null</c>) are left out.</summary>
    public static IReadOnlyDictionary<string, string> Of(string json)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind != JsonValueKind.Object)
            return values;

        foreach (var property in document.RootElement.EnumerateObject())
        {
            if (property.Value.ValueKind == JsonValueKind.String)
                values[property.Name] = property.Value.GetString()!;
        }

        return values;
    }
}
