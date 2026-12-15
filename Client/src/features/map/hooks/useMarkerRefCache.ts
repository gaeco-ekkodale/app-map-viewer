// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { useEffect, type RefObject } from "react";
import type { MarkerData } from "../../marker/types";

/**
 * Keeps a mutable marker ref aligned with the latest `MarkerData[]`.
 */
export const useMarkerRefCache = (
  markerRef: RefObject<MarkerData[]>,
  markers: MarkerData[]
) => {
  useEffect(() => {
    markerRef.current = markers; // cache for imperative consumers (fitBounds, etc.)
  }, [markerRef, markers]);
};
