// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { MapView } from "./features/map";
import { PluginShell } from "./PluginShell";
import type { ViewerProps } from "./pluginProps";

/**
 * The viewer module (`BuildingMap`): the map in the PluginHost's viewer bar, centred on the selected
 * building or address. No header and no routes; the bar frames it.
 */
function BuildingMap({ selection, select }: ViewerProps) {
  return (
    <PluginShell>
      <div className="flex h-full w-full flex-col overflow-hidden bg-light">
        <MapView selection={selection ?? null} select={select} viewer />
      </div>
    </PluginShell>
  );
}

export default BuildingMap;
