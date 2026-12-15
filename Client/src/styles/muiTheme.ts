// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { createTheme } from '@mui/material'

/**
 * A colour the PluginHost sets on the root for every module, so that all share one scheme; the
 * host's own default when the module runs on its own.
 */
const hostColour = (name: string, fallback: string) => {
	if (typeof document === 'undefined') return fallback
	return getComputedStyle(document.documentElement).getPropertyValue(name).trim() || fallback
}

/** The MUI theme of the plugin, in the host's colours. */
export const createHostTheme = () =>
	createTheme({
		palette: {
			primary: { main: hostColour('--app-color-primary', '#0d0599') },
			secondary: { main: hostColour('--app-color-secondary', '#98cdfa') },
			background: { default: hostColour('--app-color-light', '#f5f7f9') },
		},
	})
