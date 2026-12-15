// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

/**
 * Represents the geographical boundaries of the current map viewport.
 * 
 * Used to fetch only markers visible within the current map view,
 * reducing unnecessary data transfer and improving performance.
 */
export interface ViewportBounds {
  /** Northern boundary latitude in decimal degrees */
  north: number;
  
  /** Southern boundary latitude in decimal degrees */
  south: number;
  
  /** Eastern boundary longitude in decimal degrees */
  east: number;
  
  /** Western boundary longitude in decimal degrees */
  west: number;
  
  /** Current zoom level of the map */
  zoom: number;
}