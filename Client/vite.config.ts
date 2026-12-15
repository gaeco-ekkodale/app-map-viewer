// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import tailwind from "@tailwindcss/vite";
import { federation } from "@module-federation/vite";
import { ENV_KEYS } from "./env.d";

// https://vite.dev/config/
export default defineConfig(({ command }) => {
  const define: Record<string, string> = {};

  if (command === "build") {
    // In every build, whatever its mode: use placeholders that will be replaced at Docker runtime
    ENV_KEYS.forEach((key) => {
      const placeholder = `${key}_PLACEHOLDER`;
      define[`import.meta.env.${key}`] = JSON.stringify(placeholder);
    });
  }
  // In development: Vite automatically loads from .env.development

  return {
    resolve: {
      alias: {
        "@": "/src",
        "@api": "/src/api",
        "@utils": "/src/utils",
        "@shared": "/src/features/shared",
      },
    },
    define,
    plugins: [
      react(),
      tailwind(),
      federation({
        name: "map-viewer",
        // Same path as before, so the app.mfe.entrypointPath labels stay valid.
        filename: "assets/remoteEntry.js",
        // One remote entry, two modules: the app (menu entry) and the viewer, each served by a
        // container of its own (app.mfe.exposedModule).
        exposes: {
          "./App": "./src/App.tsx",
          "./BuildingMap": "./src/BuildingMap.tsx",
        },
        // Must match the PluginHost: one React tree, one router, one auth context.
        shared: {
          react: { singleton: true },
          "react-dom": { singleton: true },
          "react-router-dom": { singleton: true },
          "react-oidc-context": { singleton: true },
        },
        dts: false,
      }),
    ],
    build: {
      target: "esnext",
      rolldownOptions: {
        input: {}, // No entries, so no classic bundle is generated
        // Minified without the compress pass: docker-entrypoint.sh replaces the VITE_*_PLACEHOLDER
        // strings at container start, and compression rewrites them
        // (obj?.["X_PLACEHOLDER"] becomes obj?.X_PLACEHOLDER).
        output: { minify: { compress: false, mangle: true, codegen: true } },
      },
    },
    server: {
      host: "localhost",
      headers: {
        "Access-Control-Allow-Origin": "*",
      },
    },
  };
});
