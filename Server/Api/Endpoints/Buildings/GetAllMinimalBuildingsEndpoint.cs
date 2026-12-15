// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using FastEndpoints;
using Gaeco.MapViewer.Api.DTOs;
using Gaeco.MapViewer.Api.Services;

namespace Gaeco.MapViewer.Api.Endpoints.Buildings;

/// <summary>
/// Represents the API endpoint for retrieving all buildings with minimal location data.
/// </summary>
/// <remarks>
/// This endpoint does not require any request parameters and returns a collection of minimal buildings.
/// </remarks>
public class GetAllMinimalBuildingsEndpoint : EndpointWithoutRequest<IEnumerable<MinimalBuildingDTO>>
{
    private readonly IVisibleBuildings _buildings;
    private readonly ILogger<GetAllMinimalBuildingsEndpoint> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAllMinimalBuildingsEndpoint"/> class.
    /// </summary>
    /// <param name="buildings">The buildings the current user may see.</param>
    /// <param name="logger">The logger for logging information and errors.</param>
    public GetAllMinimalBuildingsEndpoint(IVisibleBuildings buildings, ILogger<GetAllMinimalBuildingsEndpoint> logger)
    {
        _buildings = buildings;
        _logger = logger;
    }

    /// <summary>
    /// Configures the endpoint's properties, including the route and summary information.
    /// </summary>
    public override void Configure()
    {
        Get("minimalbuildings");
        Summary(s =>
        {
            s.Summary = "Get all buildings including minimal information for display";
            s.Description = "Returns all buildings";
        });
    }

    /// <summary>
    /// Handles the asynchronous request to get all buildings with minimal display data.
    /// </summary>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public override async Task HandleAsync(CancellationToken ct)
    {
        try
        {
            var data = await _buildings.GetAsync(ct);
            var dtos = data.Select(MinimalBuildingDTO.FromDomain);
            await Send.OkAsync(dtos, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get all building locations");
            ThrowError("Retrieval failed");
        }
    }
}
