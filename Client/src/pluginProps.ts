// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import type { ComponentType } from 'react'

/** What is selected, shared by the app and the viewers of the PluginHost. */
export type Selection = { nodeId: string; classification?: string; useCaseId?: string }

/** A file a format viewer shows. */
export type FileRef = { url: string; format?: string; mimeType?: string; title?: string }

/** The host's notice, e.g. `showSnackbar('Saved', 'success')`. */
export type ShowSnackbar = (message: string, severity?: 'success' | 'info' | 'warning' | 'error', options?: unknown) => void

/**
 * The props the PluginHost passes to an app and to a viewer. A PluginHost without the viewer bar
 * passes none of them, so every field is read defensively.
 */
export type PluginProps = {
	showSnackbar?: ShowSnackbar
	/** What is selected, the same for the app and the viewers. */
	selection?: Selection | null
	/** Changes the selection; `showViewers` opens the viewer bar. */
	select?: (selection: Selection | null, options?: { showViewers?: boolean }) => void
	/** Shows a file in the matching format viewer. */
	FileViewer?: ComponentType<{ file: FileRef }>
}

/** A viewer gets the same props; a format viewer also the file. */
export type ViewerProps = PluginProps & { file?: FileRef }
