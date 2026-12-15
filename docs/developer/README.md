# app-map-viewer: developer documentation

app-map-viewer shows the buildings of the gaeco graph on a Leaflet map, as the app **Map** and as a
viewer in the PluginHost. Its server reads the graph, the use cases and the access rights from Kafka
into its own PostgreSQL database and serves each user only the buildings and values that user may read.

- [Architecture](01-architecture.md): containers, server projects, data flow, rights
- [Interfaces](02-interfaces.md): Kafka projections read, REST API, SignalR hubs
- [Data model](03-data-model.md): tables and how markers are derived
- [Configuration](04-configuration.md): package variables, server settings, client variables
- [Development](05-development.md): local start, migrations, API client, tests, troubleshooting
