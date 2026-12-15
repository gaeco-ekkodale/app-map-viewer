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
import ApiIcon from "@mui/icons-material/Api";

export const apiClientTopic: GuideTopic = {
  id: "api-client",
  title: "API Client Generation",
  description: "Automating backend communication with OpenAPI.",
  icon: <ApiIcon fontSize="large" color="primary" />,
  steps: [
    {
      label: "Why Generate?",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            Writing manual fetch calls is error-prone and tedious. This
            boilerplate includes a tool to generate a fully typed TypeScript
            client from your backend's Swagger/OpenAPI definition.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            <strong>Benefits:</strong>
          </Typography>
          <ul className="list-disc pl-6 mb-4">
            <li>Full TypeScript types for all models.</li>
            <li>Auto-completion for API endpoints.</li>
            <li>Automatic synchronization with backend changes.</li>
          </ul>
        </>
      ),
    },
    {
      label: "How to Generate",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            1. Ensure your backend is running and the Swagger UI is accessible
            (usually at <code>/swagger/index.html</code>).
          </Typography>
          <Typography sx={{ mb: 2 }}>
            2. Run the generation script in your terminal:
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`npm run generate-client`}
          </pre>
          <Typography sx={{ mb: 2 }}>
            This will update the files in <code>src/api/</code>.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            For more details on the generation tool, see the{" "}
            <a
              href="https://github.com/ferdikoomen/openapi-typescript-codegen"
              target="_blank"
              rel="noopener noreferrer"
              className="text-blue-600 hover:underline"
            >
              openapi-typescript-codegen documentation
            </a>
            .
          </Typography>
        </>
      ),
    },
    {
      label: "Using the Client",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            Import the service classes directly from <code>@/api</code>.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`import { ProjectsService } from "@/api";

// ... inside a component or hook
const loadProjects = async () => {
  try {
    const projects = await ProjectsService.getProjects();
    console.log(projects);
  } catch (error) {
    console.error("Failed to load projects", error);
  }
};`}
          </pre>
        </>
      ),
    },
    {
      label: "Configuration",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            The base configuration is handled in <code>App.tsx</code>.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`import { OpenAPI } from "./api";

// Set the base URL
OpenAPI.BASE = import.meta.env.VITE_API_URL;

// The token is set automatically by the auth effect
// OpenAPI.TOKEN = ...`}
          </pre>
          <Alert severity="warning">
            Do not modify the generated files in <code>src/api/services</code>{" "}
            or <code>src/api/models</code> manually. Your changes will be
            overwritten next time you generate!
          </Alert>
        </>
      ),
    },
  ],
};
