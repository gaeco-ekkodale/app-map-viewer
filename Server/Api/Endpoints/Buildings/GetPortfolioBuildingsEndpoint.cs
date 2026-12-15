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

/// <summary>The request for the buildings of a portfolio.</summary>
public class GetPortfolioBuildingsRequest
{
    /// <summary>The node id of the portfolio.</summary>
    [RouteParam] public string Id { get; set; } = string.Empty;
}

/// <summary>Serves the buildings of a portfolio: their markers and the buildings without one.</summary>
public class GetPortfolioBuildingsEndpoint(
    ILogger<GetPortfolioBuildingsEndpoint> logger,
    IPortfolioBuildings portfolioBuildings) : Endpoint<GetPortfolioBuildingsRequest, PortfolioBuildingsDTO>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("portfoliobuildings/{Id}");
        Summary(s =>
        {
            s.Summary = "Get the buildings of a portfolio";
            s.Description = "Returns the markers of the portfolio's buildings and the buildings without a marker";
        });
        Description(d => d
            .Produces<PortfolioBuildingsDTO>(200, "application/json")
            .Produces(404));
    }

    /// <summary>Returns 404 when the user may see no portfolio with that node id.</summary>
    public override async Task HandleAsync(GetPortfolioBuildingsRequest req, CancellationToken ct)
    {
        try
        {
            var list = await portfolioBuildings.GetAsync(req.Id, ct);
            if (list is null)
            {
                await Send.NotFoundAsync(ct);
                return;
            }

            await Send.OkAsync(PortfolioBuildingsDTO.FromDomain(list), ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // The client went away; nobody is left to answer.
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to read the buildings of portfolio {PortfolioId}", req.Id);
            ThrowError("Retrieval failed");
        }
    }
}
