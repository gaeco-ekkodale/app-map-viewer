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
import { ViewportBounds } from "../types";
import {
  MinimalbuildingsService,
  FullbuildingService,
  PortfoliobuildingsService,
  ApiError,
  CancelablePromise,
  CancelError,
} from "@/api";

import {
  mapMinimalMarkerToMarkerData,
  mapFullMarkerToMarkerData,
} from "../mappers/markerMappers";

/** Attaches abort handling to a cancelable promise. */
const attachSignal = <T>(p: CancelablePromise<T>, signal?: AbortSignal) => {
  if (!signal) return;

  if (signal.aborted) {
    p.cancel();
    return;
  }

  const onAbort = () => p.cancel();
  signal.addEventListener("abort", onAbort, { once: true });

  p.finally(() => {
    signal.removeEventListener("abort", onAbort);
  }).catch(() => undefined);
};

/** Fetches all markers and maps them to MarkerData. */
export const fetchMarkers = async (): Promise<MarkerData[]> => {
  try {
    const data = await MinimalbuildingsService.getAllMinimalBuildingsEndpoint();

    const valid = (data || []).filter(
      (d) => d.id && d.latitude !== undefined && d.longitude !== undefined
    );

    return valid.map((d) =>
      mapMinimalMarkerToMarkerData({
        id: d.id,
        useCaseId: d.useCaseId,
        classification: d.classification,
        latitude: d.latitude,
        longitude: d.longitude,
        name: d.name,
        type: d.type,
      })
    );
  } catch (error) {
    if (error instanceof ApiError) {
      console.error("[markerDataFetchers] API error fetching markers:", error.status, error.body);
    } else {
      console.error("[markerDataFetchers] Error fetching markers:", error);
    }
    throw error;
  }
};

/** Fetches minimal markers for the given viewport. */
export const fetchMarkersInViewport = async (
  bounds: ViewportBounds,
  signal?: AbortSignal
): Promise<MarkerData[]> => {
  try {
    const req = MinimalbuildingsService.getMinimalBuildingsInBoundsEndpoint(
      bounds.north,
      bounds.south,
      bounds.west,
      bounds.east
    );

    attachSignal(req, signal);

    const data = await req;

    const valid = (data || []).filter(
      (d) => d.id && d.latitude !== undefined && d.longitude !== undefined
    );

    return valid.map((d) =>
      mapMinimalMarkerToMarkerData({
        id: d.id!,
        useCaseId: d.useCaseId,
        classification: d.classification,
        latitude: d.latitude!,
        longitude: d.longitude!,
        name: d.name,
        type: d.type,
      })
    );
  } catch (error) {
    // Treat cancellations as expected.
    if (error instanceof CancelError || (error as { name?: string })?.name === "CancelError") {
      throw error;
    }

    if (error instanceof ApiError) {
      console.error(
        "[markerDataFetchers] API error fetching viewport markers:",
        error.status,
        error.body
      );
    } else {
      console.error("[markerDataFetchers] Error fetching markers in viewport:", error);
    }
    throw error;
  }
};

/** Fetches a full marker payload by id. */
export const fetchFullMarker = async (id: string, signal?: AbortSignal): Promise<MarkerData> => {
  try {
    const req = FullbuildingService.getFullBuildingByIdEndpoint(id);

    attachSignal(req, signal);

    const data = await req;

    if (!data.id || data.latitude === undefined || data.longitude === undefined) {
      throw new Error("Invalid full marker data received from API");
    }

    return mapFullMarkerToMarkerData({
      id: data.id,
      useCaseId: data.useCaseId,
      classification: data.classification,
      addressId: data.addressId,
      latitude: data.latitude!,
      longitude: data.longitude!,
      name: data.name,
      type: data.type,
      description: data.description,
      metadata: data.metadata!,
    });
  } catch (error) {
    if (error instanceof CancelError || (error as { name?: string })?.name === "CancelError") {
      throw error;
    }

    if (error instanceof ApiError) {
      console.error(
        `[markerDataFetchers] API error fetching full marker ${id}:`,
        error.status,
        error.body
      );
    } else {
      console.error(`[markerDataFetchers] Error fetching full marker ${id}:`, error);
    }
    throw error;
  }
};

/** A building of a portfolio that has no marker: no address with coordinates the user may read. */
export interface UnplacedBuilding {
  id: string;
  useCaseId: string;
  classification: string;
  name?: string;
}

/** The buildings of a portfolio: the markers and the buildings the map cannot place. */
export interface PortfolioBuildings {
  markers: MarkerData[];
  unplaced: UnplacedBuilding[];
}

/** Fetches the buildings of the portfolio with this node id. */
export const fetchPortfolioBuildings = async (
  id: string,
  signal?: AbortSignal
): Promise<PortfolioBuildings> => {
  try {
    const req = PortfoliobuildingsService.getPortfolioBuildingsEndpoint(id);

    attachSignal(req, signal);

    const data = await req;

    return {
      markers: (data.markers ?? []).map(mapMinimalMarkerToMarkerData),
      unplaced: (data.unplaced ?? []).map((b) => ({
        id: b.id,
        useCaseId: b.useCaseId,
        classification: b.classification,
        name: b.name ?? undefined,
      })),
    };
  } catch (error) {
    if (error instanceof CancelError || (error as { name?: string })?.name === "CancelError") {
      throw error;
    }

    if (error instanceof ApiError) {
      console.error(
        `[markerDataFetchers] API error fetching the buildings of portfolio ${id}:`,
        error.status,
        error.body
      );
    } else {
      console.error(`[markerDataFetchers] Error fetching the buildings of portfolio ${id}:`, error);
    }
    throw error;
  }
};
