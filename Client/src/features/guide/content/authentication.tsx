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
import SecurityIcon from "@mui/icons-material/Security";

export const authenticationTopic: GuideTopic = {
  id: "auth",
  title: "Authentication & Security",
  description: "How authentication works in Standalone vs. Host mode.",
  icon: <SecurityIcon fontSize="large" color="primary" />,
  steps: [
    {
      label: "The Dual Nature of Auth",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            Your plugin needs to work in two environments:
          </Typography>
          <ol className="list-decimal pl-6 mb-4">
            <li>
              <strong>Standalone Mode</strong> (Local Development): The plugin
              handles its own authentication using{" "}
              <code>react-oidc-context</code>.
            </li>
            <li>
              <strong>Host Mode</strong> (Production): The Host application
              handles authentication and passes the session state to the plugin.
            </li>
          </ol>
          <Typography sx={{ mb: 2 }}>
            The <code>StandaloneApp.tsx</code> wrapper takes care of the OIDC
            setup for local development, so <code>App.tsx</code> receives a
            consistent auth context in both scenarios. See{" "}
            <a
              href="https://github.com/authts/react-oidc-context"
              target="_blank"
              rel="noopener noreferrer"
              className="text-blue-600 hover:underline"
            >
              react-oidc-context
            </a>{" "}
            for library details.
          </Typography>
        </>
      ),
    },
    {
      label: "Protecting Routes",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            In <code>App.tsx</code>, we use the <code>useAuth</code> hook to
            access the user's state.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`const auth = useAuth();

if (auth.isLoading) {
  return <div>Loading...</div>;
}

if (!auth.isAuthenticated) {
  return <div>Access Denied</div>;
}`}
          </pre>
          <Typography sx={{ mb: 2 }}>
            However, usually the Host (or <code>StandaloneApp</code>) ensures
            the user is logged in before even rendering your <code>App</code>{" "}
            component.
          </Typography>
        </>
      ),
    },
    {
      label: "Token Management & Refresh",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            <strong>Crucial Concept:</strong> Your plugin does{" "}
            <strong>not</strong> need to handle token refreshing manually.
          </Typography>
          <Typography sx={{ mb: 2 }}>
            The Host application (or the OIDC provider in Standalone mode)
            automatically refreshes the access token in the background. The{" "}
            <code>auth.user</code> object is automatically updated with the new
            token.
          </Typography>
          <Alert severity="info">
            You just need to ensure your API client always uses the{" "}
            <em>current</em> token.
          </Alert>
        </>
      ),
    },
    {
      label: "Syncing Token with API Client",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            In <code>App.tsx</code>, we use a <code>useEffect</code> to keep the
            generated API client's token in sync with the auth state.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`// App.tsx

useEffect(() => {
  if (auth.user?.access_token) {
    // Update the global API configuration
    OpenAPI.TOKEN = auth.user.access_token;
  } else {
    OpenAPI.TOKEN = undefined;
  }
}, [auth]); // Re-run whenever auth state changes`}
          </pre>
          <Typography sx={{ mb: 2 }}>
            This ensures that if the token is refreshed by the Host, your API
            calls immediately start using the new token without any extra logic
            in your components.
          </Typography>
        </>
      ),
    },
  ],
};
