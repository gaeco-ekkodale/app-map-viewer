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
import FolderIcon from "@mui/icons-material/Folder";

export const projectStructureTopic: GuideTopic = {
  id: "structure",
  title: "Project Structure & Concepts",
  description: "Understand the Feature-Sliced Design and folder organization.",
  icon: <FolderIcon fontSize="large" color="primary" />,
  steps: [
    {
      label: "Overview",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            This boilerplate uses a modified{" "}
            <strong>Feature-Sliced Design</strong> approach. The goal is to keep
            the codebase maintainable and scalable by grouping related code
            together. Read more about the methodology at{" "}
            <a
              href="https://feature-sliced.design/"
              target="_blank"
              rel="noopener noreferrer"
              className="text-blue-600 hover:underline"
            >
              feature-sliced.design
            </a>
            .
          </Typography>
          <Typography sx={{ mb: 2 }}>
            The root <code>src</code> folder contains the following key
            directories:
          </Typography>
        </>
      ),
    },
    {
      label: "Entry Points & Mocks",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            The application has two main entry points:
          </Typography>
          <ul className="list-disc pl-6 mb-4">
            <li>
              <strong>StandaloneApp.tsx</strong>: The entry point for local
              development (<code>npm run dev</code>). It acts as a{" "}
              <strong>Mock Host</strong>, simulating the environment your plugin
              will run in.
            </li>
            <li>
              <strong>App.tsx</strong>: The actual plugin component exposed to
              the Host. This is what gets imported by the main application in
              production.
            </li>
          </ul>
          <Typography sx={{ mb: 2 }}>
            <strong>Mock Components:</strong>
          </Typography>
          <Typography sx={{ mb: 2 }}>
            The <code>src/mocks/MockHostNavigation.tsx</code> component
            simulates the Host's navigation bar. Together with{" "}
            <code>StandaloneApp.tsx</code>, these files ensure you can develop
            your plugin in isolation.
          </Typography>
          <Alert severity="warning">
            You generally <strong>do not need to modify</strong>{" "}
            <code>StandaloneApp.tsx</code> or{" "}
            <code>MockHostNavigation.tsx</code>. They are purely for local
            development infrastructure.
          </Alert>
        </>
      ),
    },
    {
      label: "/src/features",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            This is where the bulk of your business logic lives. Each folder
            represents a specific domain feature.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            <strong>Structure of a feature:</strong>
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`features/
  my-feature/
    components/   # UI components specific to this feature
    hooks/        # Custom hooks
    contexts/     # React Contexts
    index.ts      # Public API of the feature (exports)`}
          </pre>
          <Typography sx={{ mb: 2 }}>
            <strong>Rule:</strong> Features should be loosely coupled. Avoid
            deep dependencies between features. Use the <code>shared</code>{" "}
            feature for common code.
          </Typography>
        </>
      ),
    },
    {
      label: "/src/pages",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            Pages are the top-level components that are mapped to routes. They
            act as the "glue" that composes components from various features.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            A page component should generally be thin, primarily handling layout
            and passing data between feature components.
          </Typography>
        </>
      ),
    },
    {
      label: "/src/api",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            This folder contains the generated API client.
            <strong>
              Do not edit files in <code>api/models</code> or{" "}
              <code>api/services</code> manually.
            </strong>
          </Typography>
          <Typography sx={{ mb: 2 }}>
            Use the <code>npm run generate-client-local</code> script to
            regenerate the client from the Swagger definition.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            The <code>api/core</code> folder contains the base configuration
            (OpenAPI class) where you set the Base URL and Token.
          </Typography>
        </>
      ),
    },
  ],
};
