// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { ViewportBounds, MarkerData } from "../types";

/** Default retry settings for marker fetches. */
export const RETRY_CONFIG = {
    maxRetries: 5,
    baseDelayMs: 1000,
    maxDelayMs: 30000,
    backoffMultiplier: 2,
    jitterFactor: 0.1,
};

/** Makes a rounded key for viewport bounds. */
export function makeBoundsKey(b: ViewportBounds) {
    const r = (num: number) => Math.round(num * 10000) / 10000; // Rounded to 4 decimals.
    return { n: r(b.north), s: r(b.south), e: r(b.east), w: r(b.west) };
}

/** Calculates exponential backoff with jitter. */
export const calculateBackoffDelay = (attemptIndex: number): number => {
    const { baseDelayMs, maxDelayMs, backoffMultiplier, jitterFactor } = RETRY_CONFIG;

    const exponentialDelay = baseDelayMs * Math.pow(backoffMultiplier, attemptIndex);
    const cappedDelay = Math.min(exponentialDelay, maxDelayMs);

    const jitter = 1 + (Math.random() * 2 - 1) * jitterFactor;
    return Math.floor(cappedDelay * jitter);
};

/** Checks if a marker is inside the given bounds. */
export const isInBounds = (marker: MarkerData, bounds: ViewportBounds) => {
    const [lat, lng] = marker.position;
    return lat >= bounds.south && lat <= bounds.north && lng >= bounds.west && lng <= bounds.east;
};

/** Merges fetched viewport markers into the existing store. */
export const mergeViewport = (
    prev: MarkerData[],
    fetched: MarkerData[],
    bounds: ViewportBounds,
    getDetails: (id: string) => MarkerData | undefined
): MarkerData[] => {
    const fetchedIds = new Set(fetched.map((m) => m.id));

    // Keep out-of-bounds markers and only in-bounds that remain from the API response.
    const kept = prev.filter((m) => !isInBounds(m, bounds) || fetchedIds.has(m.id));

    const map = new Map<string, MarkerData>(kept.map((m) => [m.id, m]));

    for (const m of fetched) {
        const existing = map.get(m.id);
        const details = getDetails(m.id);

        // The fetched minimal fields win over anything held before: name, type and position are
        // exactly what a change announcement may have altered. Only the details are carried over,
        // since the viewport response has none - they are refreshed separately.
        map.set(m.id, {
            ...(existing ?? {}),
            ...m,
            description: existing?.description ?? details?.description ?? m.description,
            metadata: existing?.metadata ?? details?.metadata ?? m.metadata,
            detailsLoading: existing?.detailsLoading ?? false,
            detailsError: existing?.detailsError ?? null,
        });
    }

    return Array.from(map.values());
};
