// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { useEffect, useRef, type RefObject } from "react";
import L from "leaflet";
import type { MarkerData } from "../../marker/types";
import { createMarkerIcon } from "../../marker/utils/markerIcons";
import { buildPopupContent } from "../../marker/utils/popupBuilder";

const TOOLTIP_OPTIONS: L.TooltipOptions = {
  permanent: false,
  direction: "top",
  offset: [0, -20],
  opacity: 0.9,
};

/**
 * Configuration for the marker update hook.
 */
type UseLeafletMarkersParams = {
  mapRef: RefObject<L.Map | null>;
  markersLayerRef: RefObject<L.LayerGroup | null>;
  markers: MarkerData[];
  onMarkerClick?: (marker: MarkerData) => void;
};

/**
 * Keeps Leaflet markers in sync with the provided marker list.
 */
export const useLeafletMarkers = ({
  mapRef,
  markersLayerRef,
  markers,
  onMarkerClick,
}: UseLeafletMarkersParams) => {
  const leafletMarkersRef = useRef<Map<string, L.Marker>>(new Map());
  const paintedLayerRef = useRef<L.LayerGroup | null>(null);
  // The type each marker's icon was built for, so an icon is only rebuilt when the type changed.
  const paintedTypesRef = useRef<Map<string, MarkerData["type"]>>(new Map());

  useEffect(() => {
    const map = mapRef.current;
    const layer = markersLayerRef.current;
    if (!map || !layer) return; // Map not ready yet

    // The cache belongs to the layer it was painted into, and that layer is thrown away and
    // rebuilt whenever the map is: a remount, a hot reload, StrictMode's double-invoked effects in
    // development. Without this check the cache still names the markers of the discarded layer,
    // the diff below takes every one of them for "already on the map", and nothing is added to
    // the new one - the map draws tiles, the API reports its buildings, and not a single marker
    // appears.
    if (paintedLayerRef.current !== layer) {
      leafletMarkersRef.current = new Map();
      paintedTypesRef.current = new Map();
      paintedLayerRef.current = layer;
    }

    // Track incoming marker ids to diff against existing markers
    const newMarkerIds = new Set(markers.map((m) => m.id));
    const existingIds = new Set(leafletMarkersRef.current.keys());

    // Remove markers that no longer exist
    existingIds.forEach((id) => {
      if (!newMarkerIds.has(id)) {
        const marker = leafletMarkersRef.current.get(id);
        if (marker) {
          layer.removeLayer(marker);
          leafletMarkersRef.current.delete(id);
          paintedTypesRef.current.delete(id);
          console.info(`[MapViewer] Removed marker ${id}`);
        }
      }
    });

    // Add brand-new markers or update existing ones in place
    markers.forEach((markerData) => {
      const existingMarker = leafletMarkersRef.current.get(markerData.id);

      if (existingMarker) {
        // A change announcement may have moved or retyped the building, not only renamed it.
        const [lat, lng] = markerData.position;
        const current = existingMarker.getLatLng();
        if (current.lat !== lat || current.lng !== lng) existingMarker.setLatLng(markerData.position);

        if (paintedTypesRef.current.get(markerData.id) !== markerData.type) {
          existingMarker.setIcon(createMarkerIcon(markerData.type));
          paintedTypesRef.current.set(markerData.id, markerData.type);
        }

        const tooltip = existingMarker.getTooltip();
        if (!markerData.name) existingMarker.unbindTooltip();
        else if (tooltip) tooltip.setContent(markerData.name);
        else existingMarker.bindTooltip(markerData.name, TOOLTIP_OPTIONS);

        const popup = existingMarker.getPopup();
        if (popup) {
          popup.setContent(buildPopupContent(markerData));
          if (popup.isOpen()) popup.update();
        }
        return;
      }

      const icon = createMarkerIcon(markerData.type);
      const marker = L.marker(markerData.position, { icon });

      if (markerData.name) marker.bindTooltip(markerData.name, TOOLTIP_OPTIONS);

      marker.bindPopup(buildPopupContent(markerData));

      if (onMarkerClick) {
        marker.on("click", () => onMarkerClick(markerData));
      }

      leafletMarkersRef.current.set(markerData.id, marker);
      paintedTypesRef.current.set(markerData.id, markerData.type);
      marker.addTo(layer);
    });
  }, [mapRef, markersLayerRef, markers, onMarkerClick]);
};