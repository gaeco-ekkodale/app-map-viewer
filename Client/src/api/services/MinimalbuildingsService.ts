// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { MinimalBuildingDTO } from '../models/MinimalBuildingDTO';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class MinimalbuildingsService {
    /**
     * Get all buildings including minimal information for display
     * Returns all buildings
     * @returns MinimalBuildingDTO Success
     * @throws ApiError
     */
    public static getAllMinimalBuildingsEndpoint(): CancelablePromise<Array<MinimalBuildingDTO>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/minimalbuildings',
            errors: {
                400: `Bad Request`,
                401: `Unauthorized`,
                403: `Forbidden`,
            },
        });
    }
    /**
     * Get buildings within the specified bounding box.
     * Filters buildings using north, south, west, and east coordinates.
     * @param north Upper latitude bound (north)
     * @param south Lower latitude bound (south)
     * @param west Leftmost longitude bound (west)
     * @param east Rightmost longitude bound (east)
     * @returns MinimalBuildingDTO Success
     * @throws ApiError
     */
    public static getMinimalBuildingsInBoundsEndpoint(
        north: number,
        south: number,
        west: number,
        east: number,
    ): CancelablePromise<Array<MinimalBuildingDTO>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/minimalbuildings/bounds',
            query: {
                'north': north,
                'south': south,
                'west': west,
                'east': east,
            },
            errors: {
                400: `Bad Request`,
                401: `Unauthorized`,
                403: `Forbidden`,
            },
        });
    }
}
