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
import type L from "leaflet";
import type { ViewportBounds } from "../../marker/types";

/**
 * Optional configuration for the viewport change observer.
 */
type UseViewportChangeOptions = {
  debounceMs?: number; // debounce delay (in ms) between viewport change and callback invocation
  changeThresholdRatio?: number; // percentage movement required before firing
};

/**
 * Emits viewport changes from Leaflet with debounce and jitter suppression.
 */
export const useViewportChange = (
  mapRef: RefObject<L.Map | null>,
  onViewportChange?: (bounds: ViewportBounds) => void,
  { debounceMs = 300, changeThresholdRatio = 0.05 }: UseViewportChangeOptions = {}
) => {
  const debounceTimerRef = useRef<NodeJS.Timeout | null>(null);
  const lastViewportRef = useRef<ViewportBounds | null>(null);
  const hasInitialFetchRef = useRef(false);
  const isPopupOpenRef = useRef(false);

  useEffect(() => {
    const map = mapRef.current;
    if (!map || !onViewportChange) {
      return;
    }
    const computeViewport = (): ViewportBounds => {
      const bounds = map.getBounds();
      return {
        north: bounds.getNorth(),
        south: bounds.getSouth(),
        east: bounds.getEast(),
        west: bounds.getWest(),
        zoom: map.getZoom(),
      };
    };

    const hasViewportChangedSignificantly = (next: ViewportBounds): boolean => {
      if (!lastViewportRef.current) return true;
      const prev = lastViewportRef.current;
      if (prev.zoom !== next.zoom) return true;

      const prevWidth = prev.east - prev.west;
      const prevHeight = prev.north - prev.south;
      const prevCenterLat = (prev.north + prev.south) / 2;
      const prevCenterLng = (prev.east + prev.west) / 2;
      const nextCenterLat = (next.north + next.south) / 2;
      const nextCenterLng = (next.east + next.west) / 2;

      const latMoved = Math.abs(nextCenterLat - prevCenterLat);
      const lngMoved = Math.abs(nextCenterLng - prevCenterLng);
      const latThreshold = prevHeight * changeThresholdRatio; // ignore minor north/south movement
      const lngThreshold = prevWidth * changeThresholdRatio; // ignore minor east/west movement

      return latMoved > latThreshold || lngMoved > lngThreshold;
    };

    const emitViewport = () => {
      const next = computeViewport();
      if (!hasViewportChangedSignificantly(next)) return;
      lastViewportRef.current = next;
      onViewportChange(next);
    };

    const handleViewportChange = () => {
      if (isPopupOpenRef.current) return;
      if (debounceTimerRef.current) clearTimeout(debounceTimerRef.current);
      debounceTimerRef.current = setTimeout(() => {
        if (isPopupOpenRef.current) return;
        emitViewport();
      }, debounceMs);
    };

    // Initial fetch without debounce
    if (!hasInitialFetchRef.current) {
      hasInitialFetchRef.current = true;
      emitViewport();
    }

    const handlePopupOpen = () => {
      isPopupOpenRef.current = true;
    };

    const handlePopupClose = () => {
      isPopupOpenRef.current = false;
    };

    map.on("popupopen", handlePopupOpen);
    map.on("popupclose", handlePopupClose);
    map.on("moveend", handleViewportChange);
    map.on("zoomend", handleViewportChange);

    return () => {
      map.off("popupopen", handlePopupOpen);
      map.off("popupclose", handlePopupClose);
      map.off("moveend", handleViewportChange);
      map.off("zoomend", handleViewportChange);
      if (debounceTimerRef.current) clearTimeout(debounceTimerRef.current);
    };
  }, [mapRef, onViewportChange, debounceMs, changeThresholdRatio]);
};
