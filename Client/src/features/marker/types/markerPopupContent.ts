// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

/**
 * Represents the content displayed in a marker popup on the map.
 * 
 * Used to render information when a user clicks on a map marker,
 * including the marker's name, optional description, and metadata.
 */
export interface MarkerPopupContent {
  /** Display name of the marker; absent when the user may not read it */
  name?: string;
  
  /** Optional detailed description of the marker */
  description?: string;
  
  /** Optional additional metadata as key-value pairs */
  metadata?: Record<string, unknown>;
  
  /** Indicates if the popup content is currently being loaded */
  loading?: boolean;
  
  /** Error message if loading the popup content failed */
  error?: string | null;
}