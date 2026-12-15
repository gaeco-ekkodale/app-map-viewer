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
import ImageIcon from "@mui/icons-material/Image";

export const assetsTopic: GuideTopic = {
  id: "assets",
  title: "Assets & Icons",
  description: "Handling static assets when the public folder is not enough.",
  icon: <ImageIcon fontSize="large" color="primary" />,
  steps: [
    {
      label: "The Public Folder Problem",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            In a standard React app, you put images in the <code>public</code>{" "}
            folder and reference them like <code>/logo.png</code>.
          </Typography>
          <Alert severity="warning">
            This <strong>DOES NOT WORK</strong> reliably in a microfrontend!
          </Alert>
          <Typography sx={{ mt: 2 }}>
            When your plugin is loaded by the host, the root path <code>/</code>{" "}
            points to the <strong>Host's</strong> public folder, not yours. Your
            plugin's <code>public</code> folder contents might not be served
            where you expect them.
          </Typography>
        </>
      ),
    },
    {
      label: "Solution 1: Import Assets (Recommended)",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            The best way to handle images and icons is to import them directly
            in your TypeScript/JavaScript files. Vite will bundle them with your
            code (as base64 or hashed filenames).
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`import logo from "./assets/logo.png";

// ...

<img src={logo} alt="Logo" />`}
          </pre>
          <Typography sx={{ mb: 2 }}>
            Place your images in <code>src/assets</code> or within your feature
            folders (e.g., <code>src/features/my-feature/assets</code>).
          </Typography>
          <Typography sx={{ mb: 2 }}>
            For more information, check the{" "}
            <a
              href="https://vitejs.dev/guide/assets.html"
              target="_blank"
              rel="noopener noreferrer"
              className="text-blue-600 hover:underline"
            >
              Vite Assets Guide
            </a>
            .
          </Typography>
        </>
      ),
    },
    {
      label: "Solution 2: Material UI Icons",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            For UI icons, prefer using <strong>Material UI Icons</strong> (
            <code>@mui/icons-material</code>). These are SVG components that are
            bundled with your code and have no external dependencies.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`import DeleteIcon from "@mui/icons-material/Delete";

// ...

<DeleteIcon />`}
          </pre>
        </>
      ),
    },
    {
      label: "Solution 3: Absolute URLs (External)",
      content: (
        <>
          <Typography sx={{ mb: 2 }}>
            If you must host static files (e.g., large PDFs, videos), host them
            on an external CDN or a dedicated static file server (like an S3 object storage)
            and reference them by their full URL.
          </Typography>
          <pre className="bg-gray-100 p-3 rounded text-sm">
            {`<img src="https://my-cdn.com/images/banner.jpg" />`}
          </pre>
        </>
      ),
    },
  ],
};
