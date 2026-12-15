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
import type { FullBuildingDTO } from '../models/FullBuildingDTO';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class FullbuildingService {
    /**
     * Get full information about a building by id
     * Returns a single building with additional information
     * @param id
     * @returns FullBuildingDTO Success
     * @throws ApiError
     */
    public static getFullBuildingByIdEndpoint(
        id: string,
    ): CancelablePromise<FullBuildingDTO> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/fullbuilding/{id}',
            path: {
                'id': id,
            },
            errors: {
                400: `Bad Request`,
                401: `Unauthorized`,
                403: `Forbidden`,
                404: `Not Found`,
            },
        });
    }
}
