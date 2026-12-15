// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { MarkerType } from "../types/markerData";

// Import all marker icon SVG files
import markerIconDefault from '../assets/images/pin-sharp-circle-625-svgrepo-com.svg?raw';
import markerIconInfo from "../assets/images/pin-sharp-circle-624-svgrepo-com.svg?raw";
import markerIconWarning from "../assets/images/pin-sharp-plus-627-svgrepo-com.svg?raw";
import markerIconDanger from "../assets/images/pin-sharp-close-628-svgrepo-com.svg?raw";
import markerIconSuccess from "../assets/images/pin-sharp-minus-626-svgrepo-com.svg?raw";

// Import shadow SVG files
import markerShadowSvg from "../assets/images/marker-shadow.svg";

/**
 * Marker Icon Configuration
 * 
 * Central configuration for all marker types displayed on the map.
 * Each marker type defines its icon SVG, shadow SVG, color, and positioning properties.
 */

/**
 * Complete configuration for a single marker type.
 * 
 * Defines all visual properties and positioning required to render
 * a Leaflet marker with custom SVG icons and shadows.
 */
export interface MarkerIconConfig {
  /** Raw SVG content for the marker icon */
  iconSvg: string;
  
  /** Whether to render a shadow beneath this marker type */
  useShadow: boolean;
  
  /** Raw SVG content for the marker shadow (only rendered if useShadow is true) */
  shadowSvg: string;
  
  /** Primary color applied to the icon (hex format) */
  color: string;
  
  /** Display dimensions of the icon in pixels [width, height] */
  iconSize: [number, number];
  
  /** Pixel coordinate [x, y] of the icon that aligns with the marker's geographical position */
  iconAnchor: [number, number];
  
  /** Pixel offset [x, y] from the iconAnchor where the popup should appear */
  popupAnchor: [number, number];
  
  /** Display dimensions of the shadow in pixels [width, height] (only used if useShadow is true) */
  shadowSize: [number, number];
  
  /** Pixel coordinate [x, y] of the shadow that aligns with the marker's geographical position (only used if useShadow is true) */
  shadowAnchor: [number, number];
}

/**
 * Complete marker configuration map for all marker types.
 * 
 * **Coordinate System Explanation:**
 * - `iconSize`: Display dimensions of the icon in pixels
 * - `iconAnchor`: The point of the icon that sits at the marker's lat/lng position.
 *                 For pin-shaped icons, this should be at the bottom tip (e.g., [22, 45] = center-bottom)
 * - `popupAnchor`: Offset from the iconAnchor where the popup appears.
 *                  Typically positioned above the icon (negative Y value)
 * - `useShadow`: When true, renders the shadowSvg beneath the marker; when false, no shadow is displayed
 * - `shadowSize`: Display dimensions of the shadow (only relevant if useShadow is true)
 * - `shadowAnchor`: The point of the shadow that aligns with the marker position (only relevant if useShadow is true)
 * 
 * **Current Icon Assignments:**
 * - `default`: Circle with dot (pin-sharp-circle-625) - Blue - Shadow disabled
 * - `info`: Filled circle (pin-sharp-circle-624) - Cyan - Shadow disabled
 * - `warning`: Plus sign (pin-sharp-plus-627) - Orange - Shadow disabled
 * - `danger`: Close/X (pin-sharp-close-628) - Red - Shadow disabled
 * - `success`: Minus sign (pin-sharp-minus-626) - Green - Shadow disabled
 */
export const MARKER_CONFIG: Record<MarkerType, MarkerIconConfig> = {
  default: {
    iconSvg: markerIconDefault,
    useShadow: false,         // Shadow disabled
    shadowSvg: markerShadowSvg,
    color: "#3388ff",        // Blue
    iconSize: [45, 45],
    iconAnchor: [22, 45],    // Bottom center of pin
    popupAnchor: [1, -34],   // Above the pin
    shadowSize: [41, 41],
    shadowAnchor: [12, 41],
  },
  Office: {
    iconSvg: markerIconInfo,
    useShadow: false,         // Shadow disabled
    shadowSvg: markerShadowSvg,
    color: "#00bcd4",        // Cyan
    iconSize: [45, 45],
    iconAnchor: [22, 45],    // Bottom center of pin
    popupAnchor: [1, -34],   // Above the pin
    shadowSize: [41, 41],
    shadowAnchor: [12, 41],
  },
  Retail: {
    iconSvg: markerIconWarning,
    useShadow: false,         // Shadow disabled
    shadowSvg: markerShadowSvg,
    color: "#ff9800",        // Orange
    iconSize: [45, 45],
    iconAnchor: [22, 45],    // Bottom center of pin
    popupAnchor: [1, -34],   // Above the pin
    shadowSize: [41, 41],
    shadowAnchor: [12, 41],
  },
  danger: {
    iconSvg: markerIconDanger,
    useShadow: false,         // Shadow disabled
    shadowSvg: markerShadowSvg,
    color: "#f44336",        // Red
    iconSize: [45, 45],
    iconAnchor: [22, 45],    // Bottom center of pin
    popupAnchor: [1, -34],   // Above the pin
    shadowSize: [41, 41],
    shadowAnchor: [12, 41],
  },
  Industrial: {
    iconSvg: markerIconSuccess,
    useShadow: false,         // Shadow disabled
    shadowSvg: markerShadowSvg,
    color: "#4caf50",        // Green
    iconSize: [45, 45],
    iconAnchor: [22, 45],    // Bottom center of pin
    popupAnchor: [1, -34],   // Above the pin
    shadowSize: [41, 41],
    shadowAnchor: [12, 41],
  },
};
