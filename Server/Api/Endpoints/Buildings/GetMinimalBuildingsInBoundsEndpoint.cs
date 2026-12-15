// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.DTOs;
using Gaeco.MapViewer.Api.Endpoints.RequestValidators;
using Gaeco.MapViewer.Api.Services;
using FastEndpoints;

namespace Gaeco.MapViewer.Api.Endpoints.Buildings;

/// <summary>
/// Represents the request for retrieving a buildings within specific bounds.
/// </summary>
public class GetMinimalBuildingsInBoundsRequest
{
    /// <summary>
    /// Gets or sets the north latitude bound.
    /// </summary>
    [QueryParam] public double North { get; init; }

    /// <summary>
    /// Gets or sets the north latitude bound.
    /// </summary>
    [QueryParam] public double South { get; init; }

    /// <summary>
    /// Gets or sets the west longitude bound.
    /// </summary>
    [QueryParam] public double West { get; init; }

    /// <summary>
    /// Gets or sets the east longitude bound.
    /// </summary>
    [QueryParam] public double East { get; init; }
}

/// <summary>
/// API endpoint for retrieving buildings within specified bounds with minimal location data.
/// </summary>
public class GetMinimalBuildingsInBoundsEndpoint : Endpoint<GetMinimalBuildingsInBoundsRequest, IEnumerable<MinimalBuildingDTO>>
{
    private readonly IVisibleBuildings _buildings;
    private readonly ILogger<GetMinimalBuildingsInBoundsEndpoint> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetMinimalBuildingsInBoundsEndpoint"/> class.
    /// </summary>
    /// <param name="buildings">The buildings the current user may see.</param>
    /// <param name="logger">The logger for logging information and errors.</param>
    public GetMinimalBuildingsInBoundsEndpoint(IVisibleBuildings buildings, ILogger<GetMinimalBuildingsInBoundsEndpoint> logger)
    {
        _buildings = buildings;
        _logger = logger;
    }

    /// <summary>
    /// Configures the endpoint's properties, including the route and summary information.
    /// </summary>
    public override void Configure()
    {
        Get("minimalbuildings/bounds");
        Summary(s =>
        {
            s.Summary = "Get buildings within the specified bounding box.";
            s.Description = "Filters buildings using north, south, west, and east coordinates.";
            s.Params["North"] = "Upper latitude bound (north)";
            s.Params["South"] = "Lower latitude bound (south)";
            s.Params["West"] = "Leftmost longitude bound (west)";
            s.Params["East"] = "Rightmost longitude bound (east)";
        });
    }

    /// <summary>
    /// Handles the asynchronous request to get all buildings with minimal display data within specified bounds.
    /// </summary>
    /// <param name="req">The request containing the bounding box coordinates (North, South, West, East).</param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public override async Task HandleAsync(GetMinimalBuildingsInBoundsRequest req, CancellationToken ct)
    {
        _logger.LogDebug("Received request for minimal buildings in bounds: North={North}, South={South}, West={West}, East={East}",
            req.North, req.South, req.West, req.East);

        var result = BoundsRequestValidator.Validate(HttpContext.Request.Query);

        if (!result.IsValid)
        {
            _logger.LogWarning("Invalid bounds request. Missing: {Missing}, Invalid: {Invalid}", string.Join(", ", result.Missing), string.Join(", ", result.Invalid));

            foreach (var param in result.Missing)
                AddError(param, $"Missing required query parameter: {param}");

            foreach (var param in result.Invalid)
                AddError(param, $"Invalid numeric value for parameter: {param}");

            await Send.ErrorsAsync(cancellation: ct);
            return;
        }
        try
        {
            _logger.LogDebug("Querying repository for buildings in bounds.");
            var data = await _buildings.GetInBoundsAsync(req.North, req.South, req.West, req.East, ct);
            var dtos = data.Select(MinimalBuildingDTO.FromDomain);
            _logger.LogInformation("Found {Count} buildings in bounds.", dtos.Count());
            await Send.OkAsync(dtos, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get buildings within bounds.");
            ThrowError("Retrieval failed");
        }
    }
}
