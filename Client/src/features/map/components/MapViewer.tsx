// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { useRef, useImperativeHandle, useCallback, type Ref } from "react";
import L from "leaflet";
import "leaflet/dist/leaflet.css";
import { Box } from "@mui/material";
import type { MarkerData, ViewportBounds } from "../../marker/types";
import { MapNavigationBar } from "./MapNavigationBar";
import { LoadingIndicator } from "./LoadingIndicator";
import { useLeafletMarkers, useMapInitialization, useMarkerRefCache, useViewportChange } from "../hooks";

// Leaflet clamps to these bounds so fast zooming never scrolls past the poles.
const WORLD_BOUNDS = L.latLngBounds([-85, -180], [85, 180]);

/**
 * MapViewer renders a Leaflet map with marker overlays, navigation controls,
 * viewport reporting, and loading feedback. The map state is controlled via
 * hooks that initialize Leaflet, diff marker layers, and emit viewport
 * changes with debounce.
 */

interface MapViewerProps {
  center?: [number, number];
  zoom?: number;
  markers?: MarkerData[];
  onMarkerClick?: (marker: MarkerData) => void;
  onViewportChange?: (bounds: ViewportBounds) => void;
  viewportDebounceMs?: number;
  loading?: boolean;
  retryCount?: number;
  onZoomIn?: () => void;
  onZoomOut?: () => void;
  onCenter?: () => void;
  onSearch?: () => void;
  /** Imperative handle for parent components (React 19 passes ref as a regular prop). */
  ref?: Ref<MapViewerHandle>;
}

export interface MapViewerHandle {
  zoomIn: () => void;
  zoomOut: () => void;
  setCenter: (position: [number, number], zoom?: number) => void;
  fitBounds: () => void;
  /** Shows all these positions, zoomed in no further than `maxZoom`. */
  fitTo: (positions: [number, number][], maxZoom: number) => void;
  getMap: () => L.Map | null;
}

export const MapViewer = ({
  center = [50, 10],
  zoom = 4,
  markers = [],
  onMarkerClick,
  onViewportChange,
  viewportDebounceMs = 300,
  loading = false,
  // navigation control handlers
  onZoomIn,
  onZoomOut,
  onCenter,
  // onSearch,
  ref,
}: MapViewerProps) => {
  const mapContainerRef = useRef<HTMLDivElement>(null);
  const markersDataRef = useRef<MarkerData[]>([]);

  // Debug helper so we can capture coordinates without additional UI affordances.
  const handleMapClick = useCallback((e: L.LeafletMouseEvent) => {
    console.log(
      `Clicked coordinates: Latitude: ${e.latlng.lat}, Longitude: ${e.latlng.lng}`
    );
  }, []);

  // One-time Leaflet bootstrapping plus layer stash for markers.
  const { mapRef, markersLayerRef } = useMapInitialization(
    mapContainerRef,
    {
      center,
      zoom,
      maxBounds: WORLD_BOUNDS,
      onMapClick: handleMapClick,
    }
  );

  // Surface imperative helpers so parent components can drive the map.
  useImperativeHandle(ref, () => ({
    zoomIn: () => {
      mapRef.current?.zoomIn();
    },
    zoomOut: () => {
      mapRef.current?.zoomOut();
    },
    setCenter: (position: [number, number], zoomLevel?: number) => {
      mapRef.current?.setView(position, zoomLevel);
    },
    fitBounds: () => {
      if (markersDataRef.current.length > 0 && mapRef.current) {
        const bounds = L.latLngBounds(
          markersDataRef.current.map((m) => m.position)
        );
        mapRef.current.fitBounds(bounds, { padding: [50, 50] });
      }
    },
    fitTo: (positions: [number, number][], maxZoom: number) => {
      if (positions.length === 0 || !mapRef.current) return;
      mapRef.current.fitBounds(L.latLngBounds(positions), { padding: [50, 50], maxZoom });
    },
    getMap: () => mapRef.current,
  }));

  // Emit debounced viewport snapshots so data loaders stay efficient.
  useViewportChange(mapRef, onViewportChange, {
    debounceMs: viewportDebounceMs,
  });

  // Diff and paint markers without reloading the Leaflet map instance.
  useLeafletMarkers({
    mapRef,
    markersLayerRef,
    markers,
    onMarkerClick,
  });

  // Keep an in-memory copy so fitBounds knows what to include.
  useMarkerRefCache(markersDataRef, markers);

  return (
    <div
      style={{
        position: "relative",
        width: "100%",
        height: "100%",
      }}
    >

      {/* Leaflet map */}
      <div
        ref={mapContainerRef}
        className="h-full w-full"
        style={{
          overflow: "hidden",
          borderRadius: "inherit",
        }}
      />

      {/* Loading indicator */}
      <Box
        sx={{
          position: "absolute",
          top: 16,
          right: 16,
          height: 32,
          display: "flex",
          justifyContent: "flex-end",
          zIndex: 1000,
        }}
      >
        <LoadingIndicator loading={loading} />
      </Box>

      {/* Navigation bar */}
      <Box
        sx={{
          position: "absolute",
          top: 56,
          right: 16,
          zIndex: 1000,
        }}
      >
        <MapNavigationBar
          onZoomIn={onZoomIn}
          onZoomOut={onZoomOut}
          onCenter={onCenter}
          // onSearch={onSearch}
        />
      </Box>
    </div>
  );
};

MapViewer.displayName = "MapViewer";
