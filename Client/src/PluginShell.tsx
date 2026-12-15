// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { useAuth } from "react-oidc-context";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { CssBaseline, ThemeProvider } from "@mui/material";
import { useState, type ReactNode } from "react";
import { OpenAPI } from "./api";
import ProgressSnackbar from "./features/progress/ProgressSnackbar";
import { createHostTheme } from "./styles/muiTheme";
import "./index.css";

/** The PluginHost's token for this plugin's client, as the PluginShell rendered it last. */
let accessToken: string | undefined;
const setAccessToken = (token: string | undefined) => {
  accessToken = token;
};

OpenAPI.BASE = import.meta.env.VITE_API_URL;
OpenAPI.TOKEN = async () => accessToken ?? "";

/**
 * What the app and the viewer share: the API token from the PluginHost's auth context, the query
 * cache, the host's colours and the snackbar for the notices (`notify`).
 */
export const PluginShell = ({ children }: { children: ReactNode }) => {
  // Created once and kept: this component renders again on every token renewal.
  const [queryClient] = useState(() => new QueryClient());
  const [theme] = useState(createHostTheme);
  const auth = useAuth();

  // Set during render, so the first queries of the children already carry the token.
  setAccessToken(auth.user?.access_token);

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <ProgressSnackbar locale="en-US" />
      <QueryClientProvider client={queryClient}>{children}</QueryClientProvider>
    </ThemeProvider>
  );
};
