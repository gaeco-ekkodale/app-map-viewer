# Data model

## Tables

PostgreSQL (`map-viewer-postgres`):

| Table | What |
|---|---|
| `buildinglocation` | Key `(use_case_id, id)`. Name, type, description, latitude, longitude, the placing address (`address_id`, `address_classification_identifier`), the source property of each value (`*_property`, `name_from_address`), `updated_at`. Indexes on `(latitude, longitude)` and `(use_case_id, address_id)` |
| `graph_*`, `usecase_*`, `access_*` | Written by the projection packages only, each with its own checkpoint table |

Everything is derived from Kafka. A projection rebuilds by itself when its topic was recreated or
its position is no longer valid; an empty database is filled again from the topics.

## Markers

`BuildingMarkerHandler` runs per applied graph batch, in the projection's transaction, and keeps one
row per use case and building in `buildinglocation`:

- A building is an active node of `Guideline:Classifications:Building:ClassType`, an address one of
  `…:Address:ClassType` (`appsettings.json`, IBPDI by default).
- The predicates under `Relations` connect them, in either direction. With several addresses, the
  first by node id places the building. Without an active address with valid coordinates the
  building has no marker.
- Property candidates (`Name`, `Description`, `Type`, `Latitude`, `Longitude`) match a node's
  property identifier in full or by its last segment.
- The row stores the properties the values came from; the popup values themselves are read from the
  graph projection on request.

A portfolio (`Portfolio:ClassType`) is related to its buildings by `Portfolio:BuildingRelations`.
