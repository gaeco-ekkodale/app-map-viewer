// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { useCallback, useMemo, useState } from "react";
import { useIsFetching, useQuery, useQueryClient } from "@tanstack/react-query";
import { MarkerData, ViewportBounds } from "../types";
import {
  fetchMarkersInViewport,
  fetchFullMarker,
} from "../fetchers/markerDataFetchers";
import {
  RETRY_CONFIG,
  calculateBackoffDelay,
  makeBoundsKey,
  isInBounds,
  mergeViewport,
} from "../helpers/markerHelpers";

/** Shape of state and actions for viewport markers. */
export interface UseViewportMarkersState {
  markers: MarkerData[];
  loading: boolean;
  error: Error | null;
  retryCount: number;
  fetchMarkersForViewport: (bounds: ViewportBounds) => Promise<void>;
  refresh: () => void;
  addMarker: (marker: MarkerData) => void;
  updateMarker: (id: string, updates: Partial<MarkerData>) => void;
  removeMarker: (id: string) => void;
  fetchDetails: (id: string) => Promise<void>;
  clearError: () => void;
}

const VIEWPORT_KEY = ["viewportMarkers"] as const;

const MARKERS_STORE_KEY = ["markersStore"] as const;

/** Prefix shared by every marker details query. */
const MARKER_DETAILS_KEY = ["markerDetails"] as const;

/** Creates a stable query key for marker details. */
const markerDetailsKey = (id: string) => [...MARKER_DETAILS_KEY, id] as const;

/** Supplies markers scoped to the current viewport with TanStack Query. */
export const useViewportMarkers = (): UseViewportMarkersState => {
  const queryClient = useQueryClient();

  const [bounds, setBounds] = useState<ViewportBounds | null>(null);

  // The error the user has already acknowledged, rather than a "dismissed" flag. A flag has to be
  // reset when the next error arrives, which meant an effect that called setState during render -
  // holding the error itself makes "has this one been dismissed" something to compare, not to
  // synchronize.
  const [dismissedError, setDismissedError] = useState<Error | null>(null);

  const boundsKey = useMemo(() => (bounds ? makeBoundsKey(bounds) : null), [bounds]);

  const markersStoreQuery = useQuery({
    queryKey: MARKERS_STORE_KEY,
    queryFn: async () => {
      // Acts as a client-side marker store.
      return [] as MarkerData[];
    },
    initialData: [] as MarkerData[],
    enabled: false,
    staleTime: Infinity,
  });

  const viewportQueryKey = useMemo(
    () => [...VIEWPORT_KEY, boundsKey ?? "__no_bounds__"] as const,
    [boundsKey]
  );

  const viewportQuery = useQuery({
    queryKey: viewportQueryKey,
    queryFn: async ({ signal }) => {
      if (!bounds) return [] as MarkerData[];
      return fetchMarkersInViewport(bounds, signal);
    },
    enabled: false,
    staleTime: 0,
    gcTime: 2 * 60 * 1000,
  });

  const fetchingCount = useIsFetching({ queryKey: VIEWPORT_KEY });
  const loading = fetchingCount > 0;

  const currentError = (viewportQuery.error as Error | null) ?? null;
  const error = currentError !== null && currentError !== dismissedError ? currentError : null;
  const retryCount = viewportQuery.failureCount ?? 0;

  /** Fetches markers for given bounds and updates the store. */
  // Memoized because it is the identity every consumer keys its effects on: the map re-subscribes
  // its viewport listeners and re-diffs its markers whenever this changes, and an unmemoized
  // function changes on every render.
  const fetchMarkersForViewport = useCallback(async (nextBounds: ViewportBounds) => {
    const nextKey = [...VIEWPORT_KEY, makeBoundsKey(nextBounds)] as const;

    setBounds(nextBounds);
    setDismissedError(null);

    queryClient.resetQueries({ queryKey: nextKey, exact: true });

    queryClient.cancelQueries({ queryKey: VIEWPORT_KEY });

    // Ensure the query runs immediately for the newest bounds.
    try {
      const fetched = await queryClient.fetchQuery({
        queryKey: nextKey,
        queryFn: async ({ signal }) => {
          return fetchMarkersInViewport(nextBounds, signal);
        },
        retry: RETRY_CONFIG.maxRetries,
        retryDelay: (attemptIndex) => calculateBackoffDelay(attemptIndex),
        staleTime: 0,
        gcTime: 2 * 60 * 1000,
      });

      queryClient.setQueryData<MarkerData[]>(MARKERS_STORE_KEY, (old) =>
        mergeViewport(
          old ?? [],
          fetched,
          nextBounds,
          (id) => queryClient.getQueryData(markerDetailsKey(id))
        )
      );
    } catch (err) {
      // Query state already records the error.
      console.error("Failed to fetch markers for viewport:", err);
    }
  }, [queryClient]);

  /**
   * Brings the details already shown up to date after a change announcement.
   *
   * The viewport response carries no details, and the details cache never goes stale on its own,
   * so without this an open popup would keep showing what the building looked like when it was
   * first clicked. Only markers whose details were loaded are refetched - those in the viewport
   * right away, the others are dropped back to "not loaded" and fetch again on their next click.
   * That keeps a single announcement from turning into one request per building on the map.
   */
  const refreshLoadedDetails = useCallback(async (currentBounds: ViewportBounds) => {
    const store = queryClient.getQueryData<MarkerData[]>(MARKERS_STORE_KEY) ?? [];
    const loaded = store.filter((m) => m.metadata !== undefined);

    // Whatever is cached is suspect now, whether or not it is refetched below.
    queryClient.removeQueries({ queryKey: MARKER_DETAILS_KEY });

    const visibleIds = new Set(
      loaded.filter((m) => isInBounds(m, currentBounds)).map((m) => m.id)
    );

    queryClient.setQueryData<MarkerData[]>(MARKERS_STORE_KEY, (old) =>
      (old ?? []).map((m) =>
        m.metadata !== undefined && !visibleIds.has(m.id)
          ? { ...m, description: undefined, metadata: undefined, detailsError: null }
          : m
      )
    );

    await Promise.all(
      [...visibleIds].map(async (id) => {
        try {
          const full = await queryClient.fetchQuery({
            queryKey: markerDetailsKey(id),
            queryFn: ({ signal }) => fetchFullMarker(id, signal),
            staleTime: Infinity,
            gcTime: 30 * 60 * 1000,
            retry: 0,
          });

          queryClient.setQueryData<MarkerData[]>(MARKERS_STORE_KEY, (old) =>
            (old ?? []).map((m) =>
              m.id === id ? { ...m, ...full, detailsLoading: false, detailsError: null } : m
            )
          );
        } catch (err) {
          // The previous details stay on screen: a failed background refresh is no reason to
          // replace what the user is reading with an error. The next announcement tries again.
          console.warn(`[useViewportMarkers] Could not refresh details of ${id}.`, err);
        }
      })
    );
  }, [queryClient]);

  /**
   * Refetches the viewport currently being shown.
   *
   * Used when the server announces that the projection changed. It asks for the same bounds
   * rather than applying a pushed delta: the announcement says only that something changed, and
   * the map needs what is in its own viewport, which the server already knows how to answer.
   */
  const refresh = useCallback(() => {
    if (!bounds) return;

    void (async () => {
      await fetchMarkersForViewport(bounds);
      await refreshLoadedDetails(bounds);
    })();
  }, [bounds, fetchMarkersForViewport, refreshLoadedDetails]);

  /** Clears the current viewport error once acknowledged. A later, different error shows again. */
  const clearError = useCallback(() => {
    setDismissedError(currentError);
  }, [currentError]);

  /** Adds a marker if it belongs to the current bounds. */
  const addMarker = (marker: MarkerData) => {
    if (bounds && !isInBounds(marker, bounds)) {
      return;
    }

    queryClient.setQueryData<MarkerData[]>(MARKERS_STORE_KEY, (old) => {
      const prev = old ?? [];
      if (prev.some((m) => m.id === marker.id)) return prev;
      return [...prev, marker];
    });
  };

  /** Updates a marker by id. */
  const updateMarker = (id: string, updates: Partial<MarkerData>) => {
    queryClient.setQueryData<MarkerData[]>(MARKERS_STORE_KEY, (old) => {
      const prev = old ?? [];
      return prev.map((m) => (m.id === id ? { ...m, ...updates } : m));
    });
  };

  /** Removes a marker by id. */
  const removeMarker = (id: string) => {
    queryClient.setQueryData<MarkerData[]>(MARKERS_STORE_KEY, (old) => {
      const prev = old ?? [];
      return prev.filter((m) => m.id !== id);
    });
  };

  /** Fetches full marker details and merges them into the store. */
  const fetchDetails = async (id: string) => {
    // Skip if metadata already loaded.
    const existing = (queryClient.getQueryData<MarkerData[]>(MARKERS_STORE_KEY) ?? []).find(
      (m) => m.id === id
    );
    if (existing && existing.metadata !== undefined) return;

    // Mark marker as loading to keep UI responsive.
    queryClient.setQueryData<MarkerData[]>(MARKERS_STORE_KEY, (old) => {
      const prev = old ?? [];
      return prev.map((m) =>
        m.id === id ? { ...m, detailsLoading: true, detailsError: null } : m
      );
    });

    try {
      const full = await queryClient.fetchQuery({
        queryKey: markerDetailsKey(id),
        queryFn: async ({ signal }) => {
          return fetchFullMarker(id, signal);
        },
        staleTime: Infinity,
        gcTime: 30 * 60 * 1000,
        retry: 0,
      });

      // Merge details into store.
      queryClient.setQueryData<MarkerData[]>(MARKERS_STORE_KEY, (old) => {
        const prev = old ?? [];
        return prev.map((m) =>
          m.id === id
            ? { ...m, ...full, detailsLoading: false, detailsError: null }
            : m
        );
      });
    } catch (err) {
      const message = err instanceof Error ? err.message : "Failed to fetch full marker";

      queryClient.setQueryData<MarkerData[]>(MARKERS_STORE_KEY, (old) => {
        const prev = old ?? [];
        return prev.map((m) =>
          m.id === id ? { ...m, detailsLoading: false, detailsError: message } : m
        );
      });
    }
  };
  return {
    markers: markersStoreQuery.data ?? [],
    loading,
    error,
    retryCount,
    fetchMarkersForViewport,
    refresh,
    addMarker,
    updateMarker,
    removeMarker,
    fetchDetails,
    clearError,
  };
};
