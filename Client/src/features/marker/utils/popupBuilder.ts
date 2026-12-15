// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { MarkerData } from "../types";

/**
 * Popup Content Builder
 * 
 * Generates dynamic HTML content for Leaflet marker popups with support for
 * lazy-loaded details and progressive loading states.
 * 
 * **Loading State Machine:**
 * 
 * 1. **Initial State** (`metadata === undefined` and `!detailsLoading`)
 *    - Displays "Click to load details..." message
 *    - Indicates that full marker data has not been fetched yet
 * 
 * 2. **Loading State** (`detailsLoading === true`)
 *    - Shows an animated spinner
 *    - Indicates that marker details are currently being fetched from the API
 * 
 * 3. **Error State** (`detailsError` is set)
 *    - Displays error message with the failure reason
 *    - Allows the user to understand what went wrong
 * 
 * 4. **Loaded State** (`metadata !== undefined`)
 *    - Displays full description (if available)
 *    - Renders metadata key-value pairs in a formatted table
 *    - Shows "No additional information" if metadata exists but is empty
 * 
 * This state-driven approach ensures the popup always reflects the current
 * loading status and provides clear feedback to the user.
 */

/**
 * Builds HTML content for a marker popup based on its current loading state.
 * 
 * The generated HTML includes inline styles for self-contained rendering within
 * Leaflet popups. The content adapts dynamically based on whether marker details
 * have been loaded, are currently loading, or failed to load.
 * 
 * @param marker - The marker data object containing name, position, and optional details
 * @returns HTML string ready to be displayed in a Leaflet popup
 */
export const buildPopupContent = (marker: MarkerData): string => {
  let content = `<div style="min-width: 200px;">`;
  
  // Title - from the minimal marker data, absent when the user may not read the name
  if (marker.name) {
    content += `<h3 style="margin: 0 0 8px 0; font-size: 16px; font-weight: 600;">${marker.name}</h3>`;
  }
  
  // Loading State - show animated spinner while fetching details
  if (marker.detailsLoading) {
    content += `
      <div style="text-align: center; padding: 20px;">
        <div style="
          border: 3px solid #f3f3f3;
          border-top: 3px solid var(--app-color-primary, #0d0599);
          border-radius: 50%;
          width: 40px;
          height: 40px;
          animation: spin 1s linear infinite;
          margin: 0 auto;
        "></div>
        <p style="margin-top: 12px; font-size: 14px; color: #666;">Loading details...</p>
        <style>
          @keyframes spin {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(360deg); }
          }
        </style>
      </div>
    `;
  }
  // Error State - display error message when details fetch failed
  else if (marker.detailsError) {
    content += `
      <p style="margin: 8px 0; font-size: 14px; color: #d32f2f;">
        ⚠️ Failed to load details: ${marker.detailsError}
      </p>
    `;
  }
  // Loaded State - details have been successfully fetched
  else if (marker.metadata !== undefined) {
    // Description section (optional extended text)
    if (marker.description) {
      content += `<p style="margin: 0 0 8px 0; font-size: 14px; color: #666;">${marker.description}</p>`;
    }
    
    // Metadata section (key-value pairs)
    if (Object.keys(marker.metadata).length > 0) {
      content += `<div style="margin-top: 12px; padding-top: 8px; border-top: 1px solid #e0e0e0;">`;
      
      // Render each metadata entry as a key-value row
      Object.entries(marker.metadata).forEach(([key, value]) => {
        content += `
          <div style="display: flex; justify-content: space-between; margin-bottom: 4px; font-size: 13px;">
            <span style="font-weight: 500; color: #333;">${key}:</span>
            <span style="color: #666;">${value}</span>
          </div>
        `;
      });
      
      content += `</div>`;
    } else {
      // Metadata object exists but contains no entries
      content += `
        <p style="margin: 8px 0; font-size: 13px; color: #999; font-style: italic;">
          No additional information available.
        </p>
      `;
    }
  }
  // Initial State - details have not been loaded yet
  else {
    content += `
      <p style="margin: 8px 0; font-size: 14px; color: #999; font-style: italic;">
        Click to load details...
      </p>
    `;
  }
  
  content += `</div>`;
  
  return content;
};
