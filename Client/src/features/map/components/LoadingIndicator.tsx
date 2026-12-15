// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { CircularProgress, Chip, Box } from "@mui/material";

export interface LoadingIndicatorProps {
  loading?: boolean;
}

/**
 * LoadingIndicator renders a subtle chip only while markers are loading.
 */
export const LoadingIndicator = ({
  loading,
}: LoadingIndicatorProps) => {
  return (
    <Box>
      {loading && (
        <Chip
          icon={<CircularProgress size={16} color="inherit" />}
          label="Loading markers..."
          color="primary"
          size="small"
          variant="outlined"
          sx={{
            backgroundColor: "rgba(255, 255, 255, 0.95)",
            backdropFilter: "blur(4px)",
          }}
        />
      )}
    </Box>
  );
};
