// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

export interface MarkerData {
  id: string;
  useCaseId?: string;         // The use case the marker was read from
  classification?: string;    // The classification of the building node
  position: [number, number]; // [latitude, longitude]
  name?: string;             // Displayed on map; absent when the user may not read it
  type?: MarkerType;         // Determines color/icon
  description?: string;
  metadata?: Record<string, unknown>;
  detailsLoading?: boolean;  // True while fetching full marker
  detailsError?: string | null; // Error message if fetch failed
}

export type MarkerType = "default" | "Office" | "Retail" | "danger" | "Industrial";