// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { Paper, IconButton, Tooltip, Divider } from "@mui/material";
import {
  Add as ZoomInIcon,
  Remove as ZoomOutIcon,
  MyLocation as CenterIcon,
  // Search as SearchIcon,
} from "@mui/icons-material";

/**
 * MapNavigationBar exposes map controls (zooming, recentering, search trigger)
 * via a compact floating toolbar.
 */

export interface MapNavigationBarProps {
  onZoomIn?: () => void;
  onZoomOut?: () => void;
  onCenter?: () => void;
  // onSearch?: () => void;
}

export const MapNavigationBar = ({
  onZoomIn,
  onZoomOut,
  onCenter,
  // onSearch,
}: MapNavigationBarProps) => {
  return (
    <Paper
      elevation={2}
      sx={{
        display: "flex",
        flexDirection: "column",
        gap: 0.5,
        padding: 1,
        backgroundColor: "rgba(255, 255, 255, 0.95)",
        backdropFilter: "blur(4px)",
      }}
    >
      {/* Zoom controls */}
      <Tooltip title="Zoom In" placement="left">
        <IconButton size="small" onClick={onZoomIn} aria-label="Zoom in">
          <ZoomInIcon />
        </IconButton>
      </Tooltip>
      
      <Tooltip title="Zoom Out" placement="left">
        <IconButton size="small" onClick={onZoomOut} aria-label="Zoom out">
          <ZoomOutIcon />
        </IconButton>
      </Tooltip>

      <Divider sx={{ my: 0.5 }} />

      {/* Center map resets to the starting view exposed by parent handlers. */}
      <Tooltip title="Center Map" placement="left">
        <IconButton size="small" onClick={onCenter} aria-label="Center map">
          <CenterIcon />
        </IconButton>
      </Tooltip>

      {/* <Divider sx={{ my: 0.5 }} /> */}

      {/* Search remains a placeholder trigger. */}
      {/* <Tooltip title="Search" placement="left">
        <IconButton size="small" onClick={onSearch} aria-label="Search">
          <SearchIcon />
        </IconButton>
      </Tooltip> */}
    </Paper>
  );
};
