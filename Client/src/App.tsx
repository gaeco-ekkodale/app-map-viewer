// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { Route, Routes } from "react-router-dom";
import { MapPage } from "./features/map";
import { PluginShell } from "./PluginShell";
import type { PluginProps } from "./pluginProps";

/**
 * The app module (`App`): the map with a menu entry in the PluginHost. A click on a marker selects
 * its building; a building selected elsewhere is centred.
 */
function App({ selection, select }: PluginProps) {
  return (
    <PluginShell>
      <div className="h-full w-full overflow-hidden">
        <Routes>
          <Route path="/*" element={<MapPage selection={selection ?? null} select={select} />} />
        </Routes>
      </div>
    </PluginShell>
  );
}

export default App;
