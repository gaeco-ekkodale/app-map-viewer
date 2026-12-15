// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { IconButton, List, ListItemButton, ListItemText, Paper, Tooltip, Typography } from "@mui/material";
import { Close as CloseIcon } from "@mui/icons-material";
import type { UnplacedBuilding } from "../../marker/fetchers/markerDataFetchers";

export interface PortfolioPanelProps {
  /** How many of the portfolio's buildings are on the map. */
  placed: number;
  /** The portfolio's buildings without coordinates. */
  unplaced: UnplacedBuilding[];
  /** Selects a building without coordinates; absent outside the PluginHost. */
  onSelect?: (building: UnplacedBuilding) => void;
  /** Leaves the portfolio and shows all buildings again. */
  onClose: () => void;
}

/** What the map shows of the selected portfolio, and the buildings it cannot place. */
export const PortfolioPanel = ({ placed, unplaced, onSelect, onClose }: PortfolioPanelProps) => {
  const total = placed + unplaced.length;
  const summary =
    total === 0
      ? "This portfolio has no buildings you can see."
      : `Portfolio: ${placed} of ${total} ${total === 1 ? "building" : "buildings"} on the map`;

  return (
    <Paper elevation={2} sx={{ maxWidth: 320, minHeight: 0, display: "flex", flexDirection: "column", p: 1 }}>
      <div className="flex items-center gap-1">
        <Typography variant="body2" sx={{ flex: 1, fontWeight: 600 }}>
          {summary}
        </Typography>
        <Tooltip title="Show all buildings">
          <IconButton size="small" onClick={onClose} aria-label="Show all buildings">
            <CloseIcon fontSize="small" />
          </IconButton>
        </Tooltip>
      </div>
      {unplaced.length > 0 && (
        <>
          <Typography variant="caption" color="text.secondary" sx={{ mt: 0.5 }}>
            Without coordinates:
          </Typography>
          <List dense disablePadding sx={{ overflowY: "auto" }}>
            {unplaced.map((building) => (
              <ListItemButton
                key={building.id}
                disabled={!onSelect}
                onClick={() => onSelect?.(building)}
                sx={{ py: 0 }}
              >
                <ListItemText primary={building.name ?? "Unnamed building"} />
              </ListItemButton>
            ))}
          </List>
        </>
      )}
    </Paper>
  );
};
