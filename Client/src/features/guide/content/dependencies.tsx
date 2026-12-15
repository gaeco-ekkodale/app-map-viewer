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
import SystemUpdateAltIcon from "@mui/icons-material/SystemUpdateAlt";

export const dependenciesTopic: GuideTopic = {
  id: "dependencies",
  title: "Dependencies & Versioning",
  description: "Important rules about React versions and shared dependencies.",
  icon: <SystemUpdateAltIcon fontSize="large" color="primary" />,
  steps: [
    {
      label: "React 19 Requirement",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            This boilerplate and the Host application are currently built on{" "}
            <strong>React 19</strong>.
          </Typography>
          <Alert severity="error">
            <strong>DO NOT UPGRADE TO REACT 20</strong> (or newer major
            versions) until the Host application has been upgraded.
          </Alert>
          <Typography sx={{ mt: 2 }}>
            Microfrontends share the React instance provided by the Host. If
            your plugin tries to use a different major version of React than the
            Host, it will likely crash or fail to load. Refer to the{" "}
            <a
              href="https://react.dev/"
              target="_blank"
              rel="noopener noreferrer"
              className="text-blue-600 hover:underline"
            >
              React Documentation
            </a>{" "}
            for version-specific features.
          </Typography>
        </>
      ),
    },
    {
      label: "Shared Dependencies",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            In <code>vite.config.ts</code>, certain libraries are marked as{" "}
            <code>shared</code>:
          </Typography>
          <ul className="list-disc pl-6 mb-4">
            <li>
              <code>react</code>
            </li>
            <li>
              <code>react-dom</code>
            </li>
            <li>
              <code>react-router-dom</code>
            </li>
            <li>
              <code>react-oidc-context</code>
            </li>
          </ul>
          <Typography sx={{ mb: 2 }}>
            This means your plugin will use the version of these libraries
            provided by the Host at runtime. Always ensure your{" "}
            <code>package.json</code> versions match the Host's major versions
            to avoid compatibility issues.
          </Typography>
        </>
      ),
    },
  ],
};
