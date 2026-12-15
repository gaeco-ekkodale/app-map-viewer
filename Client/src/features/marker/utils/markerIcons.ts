// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import L from "leaflet";
import { MarkerType } from "../types";
import { MARKER_CONFIG } from "./markerIconConfig";

/**
 * Marker Icon Factory
 * 
 * Creates custom Leaflet marker icons based on marker type using SVG graphics.
 * Dynamically applies colors to SVG icons and optionally renders shadows.
 * 
 * All visual configuration (icons, shadows, colors, sizes, positioning) is centrally
 * defined in markerIconConfig.ts. This factory converts that configuration into
 * Leaflet-compatible icon instances.
 */

/**
 * Applies a color to an SVG string by replacing all fill attributes.
 * 
 * @param svgString - Raw SVG markup as a string
 * @param color - Hex color code (e.g., "#3388ff")
 * @returns SVG string with all fill attributes replaced with the specified color
 */
const applyColorToSvg = (svgString: string, color: string): string => {
  // Replace all fill="#..." with the desired color to colorize the icon
  return svgString.replace(/fill="[^"]*"/g, `fill="${color}"`);
};

/**
 * Converts an SVG string to a data URL that can be used as an image source.
 * 
 * Encodes the SVG content for use in a data URL, properly escaping special characters
 * to ensure compatibility with Leaflet's image loading.
 * 
 * @param svgString - Raw SVG markup as a string
 * @returns Data URL representation of the SVG (e.g., "data:image/svg+xml,...")
 */
const svgToDataUrl = (svgString: string): string => {
  // Encode the SVG and escape quotes for data URL compatibility
  const encoded = encodeURIComponent(svgString)
    .replace(/'/g, '%27')
    .replace(/"/g, '%22');
  return `data:image/svg+xml,${encoded}`;
};

/**
 * Creates a custom colored marker icon for use with Leaflet maps.
 * 
 * Retrieves the complete configuration from MARKER_CONFIG based on the marker type,
 * then applies:
 * - Type-specific icon SVG with dynamic color application
 * - Type-specific shadow SVG (only if `useShadow` is enabled in config)
 * - Type-specific display properties (size, anchors, popup positioning)
 * 
 * The shadow is conditionally rendered based on the `useShadow` flag to allow
 * per-type shadow control for visual flexibility.
 * 
 * @param type - The marker type to create an icon for (default: "default")
 * @returns A configured Leaflet Icon instance ready for use on the map
 */
export const createMarkerIcon = (type: MarkerType = "default"): L.Icon => {
  const config = MARKER_CONFIG[type];
  
  // Apply the type-specific color to the icon SVG
  const coloredIconSvg = applyColorToSvg(config.iconSvg, config.color);
  
  // Convert the colored SVG to a data URL for Leaflet
  const iconUrl = svgToDataUrl(coloredIconSvg);
  
  // Base icon options required for all markers
  const iconOptions: L.IconOptions = {
    iconUrl: iconUrl,
    iconSize: config.iconSize,
    iconAnchor: config.iconAnchor,
    popupAnchor: config.popupAnchor,
  };
  
  // Conditionally add shadow configuration if enabled for this marker type
  if (config.useShadow) {
    const shadowUrl = svgToDataUrl(config.shadowSvg);
    iconOptions.shadowUrl = shadowUrl;
    iconOptions.shadowSize = config.shadowSize;
    iconOptions.shadowAnchor = config.shadowAnchor;
  }
  
  return L.icon(iconOptions);
};

/**
 * Pre-configured default marker icon (blue with circle+dot).
 * 
 * Exported for convenience when a standard marker is needed without
 * explicitly calling createMarkerIcon("default").
 */
export const defaultMarkerIcon = createMarkerIcon("default");
