// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { Link, Route, Routes } from "react-router-dom";
import { Button, Typography, Box, Paper } from "@mui/material";
import { createRoute } from "../../utils/routing";

export const DemoPage = () => {
  return (
    <Box sx={{ p: 3 }}>
      <Typography variant="h4" gutterBottom>
        Demo Feature
      </Typography>
      <Typography sx={{ mb: 2 }}>
        This is a demo feature to show how routing works in this microfrontend.
      </Typography>

      <Paper sx={{ p: 2, mb: 3 }}>
        <Typography variant="h6">Navigation</Typography>
        <Box sx={{ display: "flex", gap: 2, mt: 1 }}>
          <Button
            component={Link}
            to={createRoute("/demo")}
            variant="contained"
          >
            Main View
          </Button>
          <Button
            component={Link}
            to={createRoute("/demo/details")}
            variant="outlined"
          >
            Details View
          </Button>
        </Box>
      </Paper>

      <Routes>
        <Route index element={<DemoMain />} />
        <Route path="details" element={<DemoDetails />} />
      </Routes>
    </Box>
  );
};

const DemoMain = () => (
  <Box>
    <Typography variant="h5">Main View</Typography>
    <Typography>You are currently at the root of the demo feature.</Typography>
  </Box>
);

const DemoDetails = () => (
  <Box>
    <Typography variant="h5">Details View</Typography>
    <Typography>
      This is a nested route within the demo feature. Notice how the URL changes
      but we stay within the plugin context.
    </Typography>
  </Box>
);
