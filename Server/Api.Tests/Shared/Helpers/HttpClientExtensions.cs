// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using System.Text;
using System.Text.Json;

namespace Gaeco.MapViewer.Api.Tests.Shared.Helpers;

/// <summary>
/// Extension methods for HttpClient to simplify API testing.
/// </summary>
public static class HttpClientExtensions
{
    /// <summary>
    /// Sends a GET request and deserializes the JSON response.
    /// </summary>
    public static async Task<T?> GetJsonAsync<T>(this HttpClient client, string requestUri)
    {
        var response = await client.GetAsync(requestUri);
        var content = await response.Content.ReadAsStringAsync();
        
        if (string.IsNullOrEmpty(content))
            return default;
            
        return JsonSerializer.Deserialize<T>(content, JsonSerializerOptions);
    }

    /// <summary>
    /// Sends a POST request with JSON body and returns the response.
    /// </summary>
    public static async Task<HttpResponseMessage> PostJsonAsync<T>(this HttpClient client, string requestUri, T value)
    {
        var json = JsonSerializer.Serialize(value, JsonSerializerOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        return await client.PostAsync(requestUri, content);
    }

    /// <summary>
    /// Standard JSON serializer options for API testing.
    /// </summary>
    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
}