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
import ExtensionIcon from "@mui/icons-material/Extension";

export const microfrontendTopic: GuideTopic = {
  id: "microfrontend",
  title: "Microfrontend Architecture",
  description: "Understanding Module Federation and Vite configuration.",
  icon: <ExtensionIcon fontSize="large" color="primary" />,
  steps: [
    {
      label: "What is a Microfrontend?",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            A Microfrontend is a small, independent application that can be
            composed into a larger "Host" application at runtime.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            This boilerplate is designed to be built as a{" "}
            <strong>Remote</strong> module that the Host application loads.
          </Typography>
        </>
      ),
    },
    {
      label: "Vite Configuration (vite.config.ts)",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            The magic happens in <code>vite.config.ts</code> using the{" "}
            <code>@module-federation/vite</code> plugin.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`federation({
  name: "plugin",
  filename: "assets/remoteEntry.js",
  // Modules to expose
  exposes: {
    "./App": "./src/App.tsx",
  },
  shared: {
    react: { singleton: true },
    "react-dom": { singleton: true },
    "react-router-dom": { singleton: true },
    "react-oidc-context": { singleton: true },
  },
  dts: false,
})`}
          </pre>
          <ul className="list-disc pl-6 mt-2">
            <li>
              <strong>name</strong>: The unique name of this remote module.
            </li>
            <li>
              <strong>filename</strong>: The entry file the Host will load (
              <code>assets/remoteEntry.js</code>).
            </li>
            <li>
              <strong>exposes</strong>: We expose our <code>App.tsx</code>{" "}
              component so the Host can render it.
            </li>
            <li>
              <strong>shared</strong>: Singletons shared with the Host, so
              there is only one React, router and auth context.
            </li>
          </ul>
          <Typography sx={{ mt: 2 }}>
            For advanced configuration, see the{" "}
            <a
              href="https://module-federation.io/integrations/build-tool/vite"
              target="_blank"
              rel="noopener noreferrer"
              className="text-blue-600 hover:underline"
            >
              Module Federation Vite documentation
            </a>
            .
          </Typography>
        </>
      ),
    },
    {
      label: "Build Output & Assets",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            When you run <code>npm run build</code>, Vite creates a{" "}
            <code>dist</code> folder.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            Inside <code>dist/assets</code>, you will find your compiled
            JavaScript and CSS files.
          </Typography>
          <Alert severity="info">
            The <code>remoteEntry.js</code> file in the root of{" "}
            <code>dist</code> is the "manifest" that tells the Host where to
            find your code chunks in the assets folder.
          </Alert>
        </>
      ),
    },
    {
      label: "Integration Flow",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            1. You build this project -&gt; <code>dist</code> folder.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            2. You upload the contents of the <code>dist/assets</code> folder
            via the <strong>Plugin Manager</strong>.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            3. The Plugin Manager handles the deployment and registration of
            your plugin.
          </Typography>
          <Alert severity="info">
            Please refer to the separate{" "}
            <strong>Plugin Manager Documentation</strong> for detailed upload
            instructions.
          </Alert>
        </>
      ),
    },
  ],
};
