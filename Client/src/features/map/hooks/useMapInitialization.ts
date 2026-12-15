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

type UseMapInitializationOptions = {
  center: [number, number];
  zoom: number;
  maxBounds?: L.LatLngBoundsExpression;
  tileUrl?: string;
  tileOptions?: L.TileLayerOptions;
  onMapClick?: (e: L.LeafletMouseEvent) => void;
};


/**
 * useMapInitialization creates the singleton Leaflet instance for a MapViewer
 * and returns stable refs for the map plus a marker layer group.
 */
export const useMapInitialization = (
  containerRef: RefObject<HTMLDivElement | null>,
  {
    center,
    zoom,
    maxBounds,
    tileUrl = "https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png",
    tileOptions,
    onMapClick,
  }: UseMapInitializationOptions
) => {
  const mapRef = useRef<L.Map | null>(null);
  const markersLayerRef = useRef<L.LayerGroup | null>(null);

  useEffect(() => {
    if (!containerRef.current || mapRef.current) return;

    // Map bootstraps exactly once per mount; future renders reuse the ref.
    const map = L.map(containerRef.current, {
      preferCanvas: true,
      zoomControl: false,
      worldCopyJump: false,
      maxBounds,
      maxBoundsViscosity: 2.0,
    }).setView(center, zoom);

    // Base tiles default to OSM but callers can override URL/options.
    L.tileLayer(tileUrl, {
      maxZoom: 19,
      minZoom: 2,
      noWrap: true,
      ...tileOptions,
    }).addTo(map);

    const markersLayer = L.layerGroup().addTo(map);
    markersLayerRef.current = markersLayer;
    mapRef.current = map;

    if (onMapClick) {
      map.on("click", onMapClick);
    }

    // Tear down listeners + map instance so hot reloads stay clean.
    return () => {
      if (onMapClick) {
        map.off("click", onMapClick);
      }
      mapRef.current?.remove();
      markersLayerRef.current = null;
      mapRef.current = null;
    };
  }, [containerRef, center, zoom, maxBounds, tileUrl, tileOptions, onMapClick]);

  return { mapRef, markersLayerRef };
};
