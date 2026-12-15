// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.Extensions.ServiceExtensions;
using Gaeco.MapViewer.Api.Hubs;
using Gaeco.MapViewer.Api.Options;
using Gaeco.MapViewer.Api.Services;
using Gaeco.MapViewer.Api.Utilities;
using Gaeco.MapViewer.Domain.Repositories;
using Gaeco.Access.Projection;
using Gaeco.Graph.Projection;
using Gaeco.UseCase.Projection;
using Gaeco.MapViewer.Api.Telemetry;
using FastEndpoints;
using FastEndpoints.Swagger;
using Gaeco.MapViewer.Infrastructure;
using Gaeco.MapViewer.Infrastructure.Repositories;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Reflection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
ConfigurationManager configuration = builder.Configuration;
builder.Services.AddOptions<PostgresOptions>()
    .Bind(builder.Configuration.GetSection(PostgresOptions.Postgres))
    .ValidateDataAnnotations();

// A user's token is valid here only if it names the service's own client in "aud".
builder.Services.AddOptions<KeycloakOptions>()
    .Bind(builder.Configuration.GetSection(KeycloakOptions.Keycloak))
    .Configure(o => o.Audience = AppClient.Id(configuration))
    .ValidateDataAnnotations();

builder.Services.AddOptions<GuidelineOptions>()
    .Bind(builder.Configuration.GetSection(GuidelineOptions.SectionName))
    .ValidateDataAnnotations();

builder.Services.AddOptions<RelationsOptions>()
    .Bind(builder.Configuration.GetSection(RelationsOptions.SectionName));

builder.Services.AddOptions<PortfolioOptions>()
    .Bind(builder.Configuration.GetSection(PortfolioOptions.SectionName))
    .ValidateDataAnnotations();

TelemetryOptions? telOpts = configuration.GetSection("OpenTelemetry").Get<TelemetryOptions>();
if (telOpts is null)
    throw new InvalidOperationException("OpenTelemetry configuration is missing");
builder.AddMonitoring(telOpts, Assembly.GetExecutingAssembly());

builder.Services.AddPostgres();

// One queue shared by the projection and the worker that drains it, so the concrete type is
// registered as well as the interface the projection depends on.
builder.Services.AddSingleton<BuildingChangeNotifier>();
builder.Services.AddSingleton<IBuildingChangeNotifier>(sp => sp.GetRequiredService<BuildingChangeNotifier>());
builder.Services.AddHostedService<BuildingChangeBroadcastWorker>();
builder.Services.AddHostedService<UseCaseVisibilityAnnouncer>();
builder.Services.AddSignalR();

// Tells the clients how far the projections are behind, so that they can show that data is still arriving.
builder.Services.AddSingleton<ConsumptionProgress>();
builder.Services.AddHostedService<ProgressBroadcastWorker>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserGroups, CurrentUserGroups>();
builder.Services.AddScoped<IBuildingLocationRepository, BuildingLocationRepository>();
builder.Services.AddScoped<IVisibleBuildings, VisibleBuildings>();
builder.Services.AddScoped<IFullBuildingService, FullBuildingService>();
builder.Services.AddScoped<IPortfolioBuildings, PortfolioBuildings>();

// The projections the map reads, each a Robust reader into this service's database with the login
// of the client app-map-viewer: the graph state topics of the use cases assigned to the app (the broker
// shows the client only those) and the access rights that decide which buildings and values a user
// sees.
var kafka = KafkaOptions.From(configuration);
builder.Services.AddGraphProjection<MapServiceDbContext>(o =>
{
    o.ConsumerGroup = kafka.ConsumerGroup("graph");
    o.BootstrapServers = kafka.Address;
    o.ConfigureKafka = kafka.ApplyLogin;
});
builder.Services.AddGraphProjectionHandler<BuildingMarkerHandler>();

// The use cases that exist: the graph projection removes the rows of a hidden use case once it is gone.
builder.Services.AddUseCaseProjection<MapServiceDbContext>(o =>
{
    o.ConsumerGroup = kafka.ConsumerGroup("usecase");
    o.BootstrapServers = kafka.Address;
    o.ConfigureKafka = kafka.ApplyLogin;
});

builder.Services.AddAccessProjection<MapServiceDbContext>(o =>
{
    o.ConsumerGroup = kafka.ConsumerGroup("access");
    o.BootstrapServers = kafka.Address;
    o.ConfigureKafka = kafka.ApplyLogin;
});

builder.Services.AddFastEndpoints()
    .SwaggerDocument(o =>
    {
        o.ShortSchemaNames = true;
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder => builder
            .AllowAnyOrigin()  // Allowing any origin
            .AllowAnyMethod()  // Allowing any HTTP method
            .AllowAnyHeader()); // Allowing any header
});

builder.Services.AddKeycloakAuthentication(builder.Environment);

WebApplication app = builder.Build();


// Configure the HTTP request pipeline.
app.UseCors("AllowAllOrigins");

// Respect reverse proxy headers (Traefik) for scheme/host
var fwdOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedHost | ForwardedHeaders.XForwardedProto
};
fwdOptions.KnownIPNetworks.Clear();
fwdOptions.KnownProxies.Clear();
app.UseForwardedHeaders(fwdOptions);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseFastEndpoints(c =>
{
    c.Endpoints.RoutePrefix = "api";
    c.Endpoints.ShortNames = true;
    // Keep the error body FastEndpoints 5 produced: one fixed type/title for every error, no "detail".
    c.Errors.UseProblemDetails(p =>
    {
        p.TypeTransformer = _ => "https://www.rfc-editor.org/rfc/rfc7231#section-6.5.1";
        p.TitleTransformer = _ => "One or more validation errors occurred.";
        p.DetailTransformer = _ => null;
    });
    c.Errors.ProducesMetadataType = typeof(ProblemDetails);
    c.Endpoints.Configurator = ep =>
    {
        ep.Description(d =>
            d.Produces<ProblemDetails>(400, "application/problem+json")
             .Produces(401)
             .Produces(403));
    };
    c.Binding.ValueParserFor<double>(obj =>
    {
        var s = obj.ToString();

        // Normalize: Replace comma with dot to always use InvariantCulture format (e.g., "12.3456")
        // This ensures both "12.3456" and "12,3456" are treated as decimal values
        var normalized = s.Replace(',', '.');

        // Parse using InvariantCulture (dot as decimal separator)
        if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var d))
            return new(true, d);

        return new(false, null);
    });
    c.Binding.ValueParserFor<float>(obj =>
    {
        var s = obj.ToString();
        
        var normalized = s.Replace(',', '.');

        if (float.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var f))
            return new(true, f);

        return new(false, null);
    });
});

app.UseSwaggerGen();

app.MapHealthChecks("health").AllowAnonymous();

// Announces that the projection changed. What changed is not pushed - the map refetches the
// viewport it is looking at, over the ordinary API. Anonymous on purpose (see BuildingHub):
// without it the fallback policy would refuse every browser connection outside Development.
app.MapHub<BuildingHub>(BuildingHub.Route).AllowAnonymous();
app.MapHub<ProgressHub>(ProgressHub.Route).AllowAnonymous();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MapServiceDbContext>();
    
    // Only run migrations if not in Testing environment
    if (!app.Environment.IsEnvironment("Testing"))
    {
        await db.Database.MigrateAsync();
    }
    else
    {
        // For testing, use EnsureCreated instead of migrations
        await db.Database.EnsureCreatedAsync();
    }
}

await app.RunAsync();

// Make Program accessible for testing
public partial class Program { }
