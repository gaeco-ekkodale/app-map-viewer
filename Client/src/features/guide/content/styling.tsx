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
import PaletteIcon from "@mui/icons-material/Palette";

export const stylingTopic: GuideTopic = {
  id: "styling",
  title: "Styling & UI",
  description: "Using Tailwind CSS and Material UI together.",
  icon: <PaletteIcon fontSize="large" color="primary" />,
  steps: [
    {
      label: "The Hybrid Approach",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            This boilerplate combines two powerful UI libraries:
          </Typography>
          <ul className="list-disc pl-6 mb-4">
            <li>
              <strong>Material UI (MUI)</strong>: For complex interactive
              components (Inputs, Dialogs, DataGrids).
            </li>
            <li>
              <strong>Tailwind CSS</strong>: For layout, spacing, typography,
              and custom designs.
            </li>
          </ul>
          <Typography sx={{ mb: 2 }}>
            This gives you the best of both worlds: rapid layout with Tailwind
            and robust accessibility with MUI.
          </Typography>
        </>
      ),
    },
    {
      label: "Tailwind CSS Usage",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            Tailwind is configured via <code>postcss.config.js</code>. You can
            use utility classes directly in your <code>className</code> prop.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`<div className="flex flex-col p-4 bg-white shadow-md rounded-lg">
  <h1 className="text-2xl font-bold text-gray-800">Hello World</h1>
</div>`}
          </pre>
        </>
      ),
    },
    {
      label: "Material UI Customization",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            MUI components can be styled using the <code>sx</code> prop for
            one-off overrides, or by creating a custom theme.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`<Button 
  variant="contained" 
  sx={{ mt: 2, backgroundColor: 'primary.main' }}
>
  Click Me
</Button>`}
          </pre>
          <Alert severity="info">
            Note: We use <code>@emotion/styled</code> as the styling engine for
            MUI.
          </Alert>
          <Typography sx={{ mt: 2 }}>
            For detailed documentation on components and customization, visit
            the{" "}
            <a
              href="https://mui.com/material-ui/getting-started/"
              target="_blank"
              rel="noopener noreferrer"
              className="text-blue-600 hover:underline"
            >
              Material UI Documentation
            </a>
            .
          </Typography>
        </>
      ),
    },
  ],
};
