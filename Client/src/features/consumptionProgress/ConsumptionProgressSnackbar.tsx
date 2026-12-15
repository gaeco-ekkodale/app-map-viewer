// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { useRef, useState } from 'react'
import { OpenAPI } from '@/api'
import ProgressSnackbar from '../progress/ProgressSnackbar'
import type { ProgressActivity } from '../progress/progressBoard'
import { type ConsumptionProgress, useConsumptionProgress } from './useConsumptionProgress'

type Source = {
	/** What is being done. */
	busy: string
	/** Shown for a while once it is through. */
	done: string
}

/** The streams of the service's progress hub, in the order of the snackbar. */
const SOURCES: Record<string, Source> = {
	buildings: { busy: 'Reading buildings', done: 'Buildings read' },
	rights: { busy: 'Reading access rights', done: 'Access rights read' },
}

const ORDER = Object.keys(SOURCES)

const isBusy = (progress: ConsumptionProgress) =>
	progress.pending > 0 || progress.rereading || progress.retrying

const activityOf = (progress: ConsumptionProgress, config: Source): ProgressActivity => ({
	id: progress.source,
	kind: 'consume',
	title: progress.retrying
		? `${config.busy} is stuck`
		: progress.rereading
			? `${config.busy} again from the start`
			: config.busy,
	doneTitle: config.done,
	error: progress.retrying || undefined,
	left: progress.pending,
	position: progress.applied,
})

type ConsumptionProgressSnackbarProps = {
	/** Called once a stream is through, so the map shows what it brought. */
	onCaughtUp: () => void
}

/**
 * Shows in a snackbar what the Map Service reads, from its own progress hub: the buildings of the
 * graphs of the assigned use cases and the access rights, with what is left and rebuilds.
 */
const ConsumptionProgressSnackbar = ({ onCaughtUp }: ConsumptionProgressSnackbarProps) => {
	const [activities, setActivities] = useState<ProgressActivity[]>([])
	const seen = useRef(new Map<string, ConsumptionProgress>())

	useConsumptionProgress(`${OpenAPI.BASE}/hubs/progress`, streams => {
		const next: ProgressActivity[] = []
		let through = false
		for (const progress of [...streams].sort((a, b) => ORDER.indexOf(a.source) - ORDER.indexOf(b.source))) {
			const config = SOURCES[progress.source]
			if (!config) continue
			const previous = seen.current.get(progress.source)
			seen.current.set(progress.source, progress)

			if (isBusy(progress)) {
				next.push(activityOf(progress, config))
				continue
			}

			// Through. On connecting there is nothing to compare with.
			if (previous && (isBusy(previous) || previous.applied !== progress.applied)) through = true
		}
		setActivities(next)
		if (through) onCaughtUp()
	})

	return <ProgressSnackbar activities={activities} locale='en-US' />
}

export default ConsumptionProgressSnackbar
