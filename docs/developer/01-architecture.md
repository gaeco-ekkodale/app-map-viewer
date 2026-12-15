# Architecture

## Parts

| Container | Image | What |
|---|---|---|
| `map-viewer-postgres` | `postgres:18` | The projections and the markers |
| `map-viewer-server` | `map-viewer-server` | .NET 10, FastEndpoints, EF Core. Logs in as the client `app-map-viewer`, reads Kafka, serves the API and two SignalR hubs |
| `map-viewer-client` | `map-viewer-client` | The module `App` (menu entry "Map", route `MOUNT_ROUTE`) |
| `map-viewer-building-map` | `map-viewer-client` | The module `BuildingMap`, a viewer for the classifications `https://ibpdi.org/ontology/2.0/Building`, `…/Address` and `…/Portfolio` |

Both client containers serve the same Module Federation remote (`assets/remoteEntry.js`, name
`map-viewer`); the label `app.mfe.exposedModule` picks the module. Both take the PluginHost props
`selection` and `select` (`Client/src/pluginProps.ts`).

Server projects: `Server/Api` (endpoints, hubs, projection handler, options), `Server/Domain`
(`BuildingLocation`, repository interface), `Server/Infrastructure` (`MapServiceDbContext`,
repository, migrations), each with a test project.

## Data flow

The server reads three projections (graph, use cases, access rights) from Kafka with the gaeco
projection packages ([Interfaces](02-interfaces.md)), derives one marker per building in the same
transaction ([Data model](03-data-model.md#markers)) and serves the markers through its API. The server
writes nothing to Kafka and calls no other gaeco service.

## Rights

A user sees the markers of the use cases in which a group of the token's `groups` claim has a right
on the building classification and on both coordinate properties. Name, type, description and the
other popup values are returned only with a right on their property.
