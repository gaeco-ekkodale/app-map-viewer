// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { Route, Routes } from "react-router-dom";
import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { Box } from "@mui/material";
import { MapViewer, MapViewerHandle } from "../components/MapViewer";
import { PortfolioPanel } from "../components/PortfolioPanel";
import { useBuildingChanges } from "../hooks";
import type { MarkerData, ViewportBounds } from "../../marker/types";
import { useViewportMarkers } from "../../marker/hooks/useViewportMarkers";
import {
  fetchFullMarker,
  fetchPortfolioBuildings,
  type PortfolioBuildings,
  type UnplacedBuilding,
} from "../../marker/fetchers/markerDataFetchers";
import ConsumptionProgressSnackbar from "../../consumptionProgress/ConsumptionProgressSnackbar";
import { dismissNotice, notify } from "../../progress/progressBoard";
import type { PluginProps } from "@/pluginProps";

// Initial map position, also the target of the "Center map" control.
const INITIAL_CENTER: [number, number] = [50.078462, 8.23974]; // Luisenplatz in Wiesbaden
const INITIAL_ZOOM = 6; // Country-level view

/** The zoom a selected building is shown at. */
const FOCUS_ZOOM = 17;

/** The classification whose selection shows all its buildings. */
const PORTFOLIO_CLASSIFICATION = "https://ibpdi.org/ontology/2.0/Portfolio";

/** The one notice of a failed marker fetch. */
const FETCH_ERROR_NOTICE = "map-fetch-error";

type MapViewProps = Pick<PluginProps, "selection" | "select"> & {
  /** True in the viewer bar: no progress snackbar, the PluginHost frames it. */
  viewer?: boolean;
};

/** The map as a page of the app, filling the plugin area. */
export const MapPage = (props: MapViewProps) => (
  <div className="flex h-full w-full flex-col bg-light">
    <Routes>
      <Route index element={<MapView {...props} />} />
    </Routes>
  </div>
);

/** A portfolio the map shows, with its buildings. */
type ShownPortfolio = PortfolioBuildings & { id: string };

/**
 * The map with the markers of the viewport. A click on a marker selects its building in the
 * PluginHost; a building selected elsewhere (a viewer, another app) is centred. A selected portfolio
 * shows only its buildings, fitted into view, until a node outside it is selected.
 */
export const MapView = ({ selection, select, viewer = false }: MapViewProps) => {
  const mapRef = useRef<MapViewerHandle>(null);

  const { markers, loading, error, retryCount, fetchMarkersForViewport, refresh, fetchDetails } =
    useViewportMarkers();

  const [portfolio, setPortfolio] = useState<ShownPortfolio | null>(null);
  // The portfolio the user closed; selecting it again shows it again.
  const [closedPortfolioId, setClosedPortfolioId] = useState<string | null>(null);

  const reloadPortfolio = useCallback((id: string) => {
    fetchPortfolioBuildings(id)
      .then((buildings) => setPortfolio((current) => (current?.id === id ? { ...buildings, id } : current)))
      .catch(() => undefined);
  }, []);

  // Refetches the current viewport, and the portfolio's buildings, when the server says the projection changed.
  const portfolioId = portfolio?.id ?? null;
  const handleChanged = useCallback(() => {
    refresh();
    if (portfolioId) reloadPortfolio(portfolioId);
  }, [refresh, reloadPortfolio, portfolioId]);
  useBuildingChanges(handleChanged);

  // Only after all retries; one notice, dismissed with the error.
  useEffect(() => {
    if (!error) return;
    notify({
      id: FETCH_ERROR_NOTICE,
      severity: "error",
      title: "Failed to load markers",
      detail: error.message || "Unable to connect to the backend",
    });
    return () => dismissNotice(FETCH_ERROR_NOTICE);
  }, [error]);

  // The node this map selected last, so its own selection does not move the map again.
  const selectedHere = useRef<string | null>(null);

  const handleMarkerClick = useCallback(
    async (marker: MarkerData) => {
      selectedHere.current = marker.id;
      select?.({ nodeId: marker.id, classification: marker.classification, useCaseId: marker.useCaseId });
      if (marker.metadata === undefined && !marker.detailsLoading) {
        await fetchDetails(marker.id);
      }
    },
    [fetchDetails, select],
  );

  const nodeId = selection?.nodeId ?? null;
  const classification = selection?.classification;
  useEffect(() => {
    if (!nodeId) {
      // After an empty selection, selecting the same building again centres it.
      selectedHere.current = null;
      return;
    }
    if (nodeId === selectedHere.current) return;
    selectedHere.current = nodeId;
    const controller = new AbortController();
    const showPortfolio = () =>
      fetchPortfolioBuildings(nodeId, controller.signal).then((buildings) => {
        setPortfolio({ ...buildings, id: nodeId });
        setClosedPortfolioId(null);
        mapRef.current?.fitTo(buildings.markers.map((m) => m.position), FOCUS_ZOOM);
      });
    if (classification === PORTFOLIO_CLASSIFICATION) {
      showPortfolio().catch(() => undefined);
    } else {
      // The building, or the one the selected address places; without a classification the node
      // may also be a portfolio. Nothing to show for any other node.
      fetchFullMarker(nodeId, controller.signal)
        .then((building) => mapRef.current?.setCenter(building.position, FOCUS_ZOOM))
        .catch(() => (classification === undefined && !controller.signal.aborted ? showPortfolio() : undefined))
        .catch(() => undefined);
    }
    return () => controller.abort();
  }, [nodeId, classification]);

  // The portfolio stays shown while it or one of its buildings is selected.
  const shownPortfolio =
    portfolio &&
    portfolio.id !== closedPortfolioId &&
    nodeId !== null &&
    (nodeId === portfolio.id ||
      portfolio.markers.some((m) => m.id === nodeId) ||
      portfolio.unplaced.some((b) => b.id === nodeId))
      ? portfolio
      : null;

  // The portfolio's markers, with the details the viewport store has loaded for them.
  const shownMarkers = useMemo(() => {
    if (!shownPortfolio) return markers;
    const loaded = new Map(markers.map((m) => [m.id, m]));
    return shownPortfolio.markers.map((m) => loaded.get(m.id) ?? m);
  }, [markers, shownPortfolio]);

  const selectUnplaced = useCallback(
    (building: UnplacedBuilding) => {
      selectedHere.current = building.id;
      select?.({ nodeId: building.id, classification: building.classification, useCaseId: building.useCaseId });
    },
    [select],
  );

  const handleViewportChange = useCallback(
    (bounds: ViewportBounds) => {
      // MapViewer debounces viewport changes, so this won't flood requests during panning/zooming.
      void fetchMarkersForViewport(bounds);
    },
    [fetchMarkersForViewport],
  );

  return (
    <div className="relative flex flex-1 flex-col overflow-hidden">
      <MapViewer
        ref={mapRef}
        center={INITIAL_CENTER}
        zoom={INITIAL_ZOOM}
        markers={shownMarkers}
        onMarkerClick={handleMarkerClick}
        onViewportChange={handleViewportChange}
        loading={loading}
        retryCount={retryCount}
        onZoomIn={() => mapRef.current?.zoomIn()}
        onZoomOut={() => mapRef.current?.zoomOut()}
        onCenter={() => mapRef.current?.setCenter(INITIAL_CENTER, INITIAL_ZOOM)}
      />
      {shownPortfolio && (
        <Box
          sx={{
            position: "absolute",
            top: 16,
            left: 16,
            maxHeight: "calc(100% - 32px)",
            display: "flex",
            flexDirection: "column",
            zIndex: 1000,
          }}
        >
          <PortfolioPanel
            placed={shownPortfolio.markers.length}
            unplaced={shownPortfolio.unplaced}
            onSelect={select ? selectUnplaced : undefined}
            onClose={() => setClosedPortfolioId(shownPortfolio.id)}
          />
        </Box>
      )}
      {!viewer && <ConsumptionProgressSnackbar onCaughtUp={refresh} />}
    </div>
  );
};
