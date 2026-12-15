// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { MarkerData } from "../types/markerData";
import { MinimalBuildingDTO, FullBuildingDTO } from "@/api";

/**
 * Marker Mappers
 *
 * Maps backend DTOs into UI `MarkerData` objects used by the marker
 * feature. Centralizing mapping logic here keeps the UI code DTO-agnostic
 * and provides a single place to normalize types, default values and shape.
 *
 * Exports:
 * - `mapMinimalMarkerToMarkerData` — maps minimal building DTOs to partial
 *   `MarkerData` (id, position, name, type, loading/error defaults).
 * - `mapFullMarkerToMarkerData` — maps full building DTOs including
 *   `description` and `metadata`.
 */

/**
 * Maps a `MinimalBuildingDTO` into `MarkerData`
 */
export const mapMinimalMarkerToMarkerData = (
    backendMarker: MinimalBuildingDTO
): MarkerData => {
    const typeMap: Record<string, MarkerData["type"]> = {
        default: "default",
        Office: "Office",
        Retail: "Retail",
        danger: "danger",
        Industrial: "Industrial",
    };

    return {
        id: backendMarker.id,
        useCaseId: backendMarker.useCaseId,
        classification: backendMarker.classification,
        position: [backendMarker.latitude, backendMarker.longitude],
        name: backendMarker.name ?? undefined,
        type: typeMap[backendMarker.type || "default"] || "default",
        detailsLoading: false,
        detailsError: null,
    };
};

/**
 * Maps a `FullBuildingDTO` into `MarkerData`, including description and metadata.
 */
export const mapFullMarkerToMarkerData = (
  backendMarker: FullBuildingDTO
): MarkerData => {
  const typeMap: Record<string, MarkerData["type"]> = {
    default: "default",
    Office: "Office",
    Retail: "Retail",
    danger: "danger",
    Industrial: "Industrial"
  };

  return {
    id: backendMarker.id,
    useCaseId: backendMarker.useCaseId,
    classification: backendMarker.classification,
    position: [backendMarker.latitude, backendMarker.longitude],
    name: backendMarker.name ?? undefined,
    type: typeMap[backendMarker.type || "default"] || "default",
    description: backendMarker.description ?? undefined,
    metadata: backendMarker.metadata,
    detailsLoading: false,
    detailsError: null,
  };
};
