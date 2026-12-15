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
import RouteIcon from "@mui/icons-material/Route";

export const routingTopic: GuideTopic = {
  id: "routing",
  title: "Routing & Sub-routes",
  description: "Mastering navigation in a microfrontend environment.",
  icon: <RouteIcon fontSize="large" color="primary" />,
  steps: [
    {
      label: "The Challenge",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            In a microfrontend architecture, your application does not own the
            root path (<code>/</code>). It is mounted at a specific sub-path
            (e.g., <code>/plugins/my-plugin</code>) by the host application.
          </Typography>
          <Alert severity="info">
            We use the <code>VITE_MOUNT_PATH</code> environment variable to
            handle this dynamic prefix.
          </Alert>
        </>
      ),
    },
    {
      label: "Defining Routes",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            In <code>App.tsx</code>, you define your routes relative to the
            mount path. We use{" "}
            <a
              href="https://reactrouter.com/"
              target="_blank"
              rel="noopener noreferrer"
              className="text-blue-600 hover:underline"
            >
              React Router
            </a>{" "}
            for navigation.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`<Routes>
  {/* Matches /{mount-path}/ */}
  <Route path="/" element={<HomePage />} />
  
  {/* Matches /{mount-path}/details */}
  <Route path="/details" element={<DetailsPage />} />
  
  {/* Matches /{mount-path}/settings/* (nested routes) */}
  <Route path="/settings/*" element={<SettingsPage />} />
</Routes>`}
          </pre>
        </>
      ),
    },
    {
      label: "Nested Sub-routes",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            For complex features, you often need nested routing.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            1. In <code>App.tsx</code>, define a parent route with a wildcard:
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm mb-2">
            {`<Route path="/projects/*" element={<ProjectsPage />} />`}
          </pre>
          <Typography sx={{ mb: 2 }}>
            2. In <code>ProjectsPage.tsx</code>, render another{" "}
            <code>Routes</code> container. Note that paths here are relative to
            the parent route!
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`const ProjectsPage = () => {
  return (
    <Routes>
      {/* Matches /projects/ */}
      <Route path="/" element={<ProjectList />} />
      
      {/* Matches /projects/:id */}
      <Route path="/:id" element={<ProjectDetails />} />
    </Routes>
  );
};`}
          </pre>
        </>
      ),
    },
    {
      label: "Navigation & Links",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            When using the <code>Link</code> component or{" "}
            <code>useNavigate</code> hook from <code>react-router-dom</code>,
            relative paths usually work as expected within the router context.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            However, if you need to construct an absolute URL (e.g., for an
            external redirect or a deep link), you must prepend the mount path.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            Use the helper from <code>src/utils/routing.ts</code>:
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`import { createRoute } from "@/utils/routing";

// Returns "/{mount-path}/dashboard"
const link = createRoute("/dashboard");`}
          </pre>
        </>
      ),
    },
  ],
};
