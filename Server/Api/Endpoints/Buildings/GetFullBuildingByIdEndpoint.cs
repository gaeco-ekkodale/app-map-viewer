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
using Gaeco.MapViewer.Api.Services;
using FastEndpoints;

namespace Gaeco.MapViewer.Api.Endpoints.Buildings;

/// <summary>
/// Represents the request for retrieving a building with all information by its ID.
/// </summary>
public class GetFullBuildingByIdRequest
{
    /// <summary>
    /// Gets or sets the node id of the building, or of the address that places it.
    /// </summary>
    [RouteParam] public string Id { get; set; } = string.Empty;
}

/// <summary>
/// Represents the API endpoint for retrieving full building data by its unique identifier,
/// including name, type, description, address coordinates and the remaining imported properties.
/// </summary>
public class GetFullBuildingByIdEndpoint : Endpoint<GetFullBuildingByIdRequest, FullBuildingDTO>
{
    private readonly ILogger<GetFullBuildingByIdEndpoint> _logger;
    private readonly IFullBuildingService _fullBuildingService;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetFullBuildingByIdEndpoint"/> class.
    /// </summary>
    /// <param name="logger">The logger for logging information and errors.</param>
    /// <param name="fullBuildingService">The service used to retrieve full building data.</param>
    public GetFullBuildingByIdEndpoint(
        ILogger<GetFullBuildingByIdEndpoint> logger,
        IFullBuildingService fullBuildingService)
    {
        _logger = logger;
        _fullBuildingService = fullBuildingService ?? throw new ArgumentNullException(nameof(fullBuildingService));
    }

    /// <summary>
    /// Configures the endpoint route, summary, and response type descriptions.
    /// </summary>
    public override void Configure()
    {
        Get("fullbuilding/{Id}");
        Summary(s =>
        {
            s.Summary = "Get full information about a building by id";
            s.Description = "Returns a single building with additional information";
        });
        Description(d => d
            .Produces<FullBuildingDTO>(200, "application/json")
            .Produces(404));
    }

    /// <summary>
    /// Handles the request by reading the building out of the Map Service's own projection.
    /// Returns 404 when the user may see no building with that node id.
    /// </summary>
    /// <param name="req">The request containing the building ID to retrieve.</param>
    /// <param name="ct">A cancellation token for the async operation.</param>
    public override async Task HandleAsync(GetFullBuildingByIdRequest req, CancellationToken ct)
    {
        try
        {
            var dto = await _fullBuildingService.GetFullBuildingAsync(req.Id, ct);

            if (dto is null)
            {
                _logger.LogWarning("No building projected for BuildingId={BuildingId}", req.Id);
                await Send.NotFoundAsync(ct);
                return;
            }

            await Send.OkAsync(dto, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // The client went away or the host is shutting down - nothing failed, and there is
            // nobody left to send an error to.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to read building {BuildingId} from the projection", req.Id);
            ThrowError("Retrieval failed");
        }
    }
}
