// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { Typography, Alert } from "@mui/material";
import { GuideTopic } from "../types";
import SettingsIcon from "@mui/icons-material/Settings";

export const envVarsTopic: GuideTopic = {
  id: "env-vars",
  title: "Environment Variables",
  description: "How configuration is baked into the build.",
  icon: <SettingsIcon fontSize="large" color="primary" />,
  steps: [
    {
      label: "Build-Time Replacement",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            This boilerplate uses Vite's standard environment variable handling.
            Variables starting with <code>VITE_</code> are statically replaced
            at build time.
          </Typography>
          <Alert severity="info">
            This means you must rebuild the application to change these values.
            There is no runtime <code>window.env</code> injection in this
            specific boilerplate version.
          </Alert>
          <Typography sx={{ mt: 2 }}>
            Learn more in the{" "}
            <a
              href="https://vitejs.dev/guide/env-and-mode.html"
              target="_blank"
              rel="noopener noreferrer"
              className="text-blue-600 hover:underline"
            >
              Vite Env Variables Guide
            </a>
            .
          </Typography>
        </>
      ),
    },
    {
      label: "Type Safety (env.d.ts)",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            To get TypeScript intellisense and type checking for your variables,
            you must define them in <code>src/env.d.ts</code>.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`// src/env.d.ts

export const ENV_SCHEMA = {
  VITE_API_URL: "http://localhost:5000",
  VITE_MOUNT_PATH: "map",
  VITE_KEYCLOAK_AUTHORITY: "http://localhost:9345",
  VITE_KEYCLOAK_CLIENT_ID: "app-map-viewer-client",
} as const;

export const ENV_KEYS = Object.keys(ENV_SCHEMA) as Array<keyof typeof ENV_SCHEMA>;

type GeneratedEnv = {
  readonly [K in keyof typeof ENV_SCHEMA]: string;
};

declare global {
  interface ImportMetaEnv extends GeneratedEnv {}
  interface ImportMeta {
    readonly env: ImportMetaEnv;
  }
}`}
          </pre>
          <Typography sx={{ mb: 2 }}>
            Now, when you type <code>import.meta.env.</code>, your IDE will
            suggest your variables.
          </Typography>
        </>
      ),
    },
    {
      label: "Local Development (.env)",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            For local development, create a <code>.env</code> file in the{" "}
            <code>Client</code> root directory.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`# .env
VITE_API_URL=http://localhost:5000
VITE_MOUNT_PATH=my-plugin
VITE_KEYCLOAK_AUTHORITY=https://auth.example.com/realms/myrealm
VITE_KEYCLOAK_CLIENT_ID=my-client`}
          </pre>
          <Typography sx={{ mb: 2 }}>
            <strong>Note:</strong> You can also use <code>.env.local</code> to
            override values locally without committing them to Git.
          </Typography>
        </>
      ),
    },
    {
      label: "Using Variables",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            Access them via <code>import.meta.env</code>.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`const apiUrl = import.meta.env.VITE_API_URL;

if (!apiUrl) {
  console.error("API URL is missing!");
}`}
          </pre>
        </>
      ),
    },
  ],
};
