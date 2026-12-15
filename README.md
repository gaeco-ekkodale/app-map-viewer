<div align="center">
  <img src="https://raw.githubusercontent.com/gaeco-ekkodale/.github/main/assets/gaeco_logo_horizontal_color.png" width="200" alt="gaeco logo">

  # app-map-viewer

  <em>Buildings on an interactive map at the coordinates of their addresses, as an app and as a viewer of the PluginHost.</em>

  [![License](https://img.shields.io/badge/license-fair--code-blue.svg)](LICENSE.md)
  [![Version](https://img.shields.io/github/v/release/gaeco-ekkodale/app-map-viewer)](../../releases)

  [gaeco-ekkodale Organization](https://github.com/gaeco-ekkodale) · [All Repos](https://github.com/orgs/gaeco-ekkodale/repositories)
</div>

---

gaeco (Graphs for Architecture, Engineering, Construction, Operations) is an event-driven microservice platform for BIM data management. It translates external building-industry standards (IFC, IBPDI, Brick Schema, ASHRAE 223 and others) into a shared, versioned classification and relationship model (Guideline + Ontology) and exposes consistent, graph-based building data (Instance) across use cases and departments — without forcing every consumer onto one rigid schema. Built for organizations managing building/portfolio data across disconnected departmental systems (construction, facilities management, leasing, accounting) that need automatic, reliable data propagation instead of manual, error-prone hand-offs.

> This project is licensed under the [Source Available](LICENSE.md). Source code is viewable and usable; commercial use is restricted.

# app-map-viewer

Shows the buildings of the gaeco graph on an interactive map (Leaflet), at the coordinates of their
addresses. The app **Map** has a menu entry in the PluginHost; the viewer **Map** shows the same map in
the viewer bar for a selected building, address or portfolio. The server reads the graph of the use
cases assigned to the app, the use cases and the access rights from Kafka into its own PostgreSQL
database and serves each user only the buildings and values that user's groups may read.

## Running it

The app is part of the gaeco platform and is installed as a package by the AppOrchestrator
(`_docker/manifest.yaml`, `_docker/docker-compose.yml`, `_docker/.env.schema.yaml`). To start the
platform, see the [quickstart](https://github.com/gaeco-ekkodale/gaeco). An admin assigns a use case
to the app (Platform Config) and gives a user group rights on the building and address
classifications in it; without buildings related to addresses with coordinates the map stays empty.

## Develop locally

With the gaeco platform running locally, from the repository root:

| Command | What it does |
|---|---|
| `start.bat 1 [channel]` | starts the app from images, no build; channel `1` latest-dev, `2` latest-test, `3` latest, `4` the tags in `_docker/.env` |
| `start.bat 2` | builds the images from local source, then starts the app |
| `start.bat 3` | builds the images, starts nothing |
| `start.bat nobuild` | mode 1 with the tags in `_docker/.env` |

`start.bat` creates a missing `_docker/.env` from `.env.example`. The server image needs
`_docker/nuget.config` (copy `nuget.config.example`, git-ignored) for the `Gaeco.*` packages. By hand:
`cd _docker && docker compose -f docker-compose.yml -f docker-compose.override.yml up -d`.

| Container | Local port |
|---|---|
| `map-viewer-postgres` | 5469 |
| `map-viewer-server` | 5578 (`/swagger`, `/health`) |
| `map-viewer-client` (module `App`) | 3135 |
| `map-viewer-building-map` (module `BuildingMap`) | 3146 |

Server and client alone:

```bash
cd Server/Api && dotnet run                    # http://localhost:5051, appsettings.Development.json
dotnet test Gaeco.MapViewer.sln                # from the repository root
cd Client && npm ci && npm run dev             # standalone on http://localhost:5173
cd Client && npm run build && npm run lint && npm test
```

Build as the pipelines do (NUKE, `build/`): `./build.ps1` or `./build.sh`.

## Documentation

- [docs/user/](docs/user/README.md): using the map and the viewer
- [docs/developer/](docs/developer/README.md): [architecture](docs/developer/01-architecture.md),
  [interfaces](docs/developer/02-interfaces.md), [data model](docs/developer/03-data-model.md),
  [configuration](docs/developer/04-configuration.md), [development](docs/developer/05-development.md)
- Writing a gaeco app: [modules guide](https://github.com/gaeco-ekkodale/gaeco/tree/main/docs/developer/modules),
  [app template](https://github.com/gaeco-ekkodale/app-boilerplate)

## License

[Source Available](LICENSE.md): the source code is viewable and usable; commercial use is restricted.
