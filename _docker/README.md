# Map Service

Buildings of the gaeco graph on an interactive map, at the coordinates of their addresses.

- **App "Map"** (menu entry): the map with the buildings of the viewport. A click on a marker opens
  its values and selects the building in the PluginHost.
- **Viewer "Map"**: the same map in the PluginHost's viewer bar, centred on a selected building or
  address; a selected portfolio shows its buildings and lists those without coordinates.

A user sees the buildings of the use cases assigned to the app (and visible to its Kafka client) in
which one of the user's groups has a right on the building classification, and only the values those
groups may read.

## Requirements

- The gaeco platform: Kafka, Keycloak, the PluginHost and the services of the use cases, access
  rights and guidelines.
- Building and address nodes with coordinates, related by the configured predicate, in at least one
  use case.

## Containers

| Container | What |
|---|---|
| `map-viewer-postgres` | PostgreSQL 18 with the projections and the markers |
| `map-viewer-server` | The backend (client `app-map-viewer`), reads the graph state topics of its assigned use cases and the access rights |
| `map-viewer-client` | The app module `App` |
| `map-viewer-building-map` | The viewer module `BuildingMap` |

The data model (building and address classification, property names, relation) is set in
`Server/Api/appsettings.json`. The API is reachable at `map.api.${DOMAIN}`.
