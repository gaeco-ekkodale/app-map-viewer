// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { useEffect, useRef } from "react";
import { HubConnectionBuilder, HubConnectionState, LogLevel } from "@microsoft/signalr";
import { OpenAPI } from "@/api";

/** The hub method the server calls when the projection changed. */
const BUILDINGS_CHANGED = "BuildingsChanged";

/** The route the hub is served on, matching `BuildingHub.Route` on the server. */
const HUB_PATH = "/hubs/buildings";

/** Back-off between attempts at the first connection; the last value repeats. */
const START_RETRY_DELAYS_MS = [2_000, 5_000, 10_000, 30_000];

/**
 * Keeps the map in step with the projection while it is open.
 *
 * The server announces that something changed and nothing more - no rows, no ids. The map then
 * refetches the viewport it is actually looking at, over the ordinary API. That keeps the push
 * channel free of data a client may not be allowed to see, and free of buildings that are not on
 * screen anyway.
 *
 * @param onChanged Called when the projection changed. Its identity may change freely - the
 * connection is built once and reads the latest one through a ref.
 */
export const useBuildingChanges = (onChanged: () => void) => {
  // Held in a ref so the connection survives a changing callback. Rebuilding a web socket because
  // a closure changed identity would drop announcements whenever the viewport moved.
  const onChangedRef = useRef(onChanged);

  useEffect(() => {
    onChangedRef.current = onChanged;
  }, [onChanged]);

  useEffect(() => {
    const base = OpenAPI.BASE;

    if (!base) {
      // Nothing to connect to. The map still works; it just will not update by itself.
      console.warn("[useBuildingChanges] No API base configured, live updates are off.");
      return;
    }

    const connection = new HubConnectionBuilder()
      .withUrl(`${base}${HUB_PATH}`, {
        // The hub is unauthenticated, and the API allows any origin. A credentialed request
        // against a wildcard origin is refused by the browser, so this has to be off.
        withCredentials: false,
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    connection.on(BUILDINGS_CHANGED, (useCaseId: string) => {
      console.info(`[useBuildingChanges] Use case ${useCaseId} changed, refetching the viewport.`);
      onChangedRef.current();
    });

    // Announcements sent while the connection was down are gone - the server does not keep them.
    // Refetching once on reconnect is what closes that gap.
    connection.onreconnected(() => {
      console.info("[useBuildingChanges] Reconnected, refetching the viewport.");
      onChangedRef.current();
    });

    // withAutomaticReconnect only covers a connection that was up once, so the first start is
    // retried here until it succeeds or the component unmounts.
    let disposed = false;
    let retryTimer: ReturnType<typeof setTimeout> | undefined;

    const start = async (attempt: number) => {
      try {
        await connection.start();
        if (disposed) return;

        // The map fetched its buildings before the connection was up, and announcements sent in
        // between are gone - so refetch once, as after a reconnect.
        onChangedRef.current();
      } catch (error) {
        if (disposed) return;

        // Logged, not surfaced: until this succeeds the map is exactly as usable as it was
        // before, it just does not update on its own.
        const delay = START_RETRY_DELAYS_MS[Math.min(attempt, START_RETRY_DELAYS_MS.length - 1)];
        console.warn(`[useBuildingChanges] Could not connect, retrying in ${delay / 1000}s.`, error);
        retryTimer = setTimeout(() => void start(attempt + 1), delay);
      }
    };

    void start(0);

    return () => {
      disposed = true;
      clearTimeout(retryTimer);
      connection.off(BUILDINGS_CHANGED);

      if (connection.state !== HubConnectionState.Disconnected) {
        void connection.stop();
      }
    };
  }, []);
};
