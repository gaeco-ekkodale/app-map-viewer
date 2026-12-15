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
import type { PortfolioBuildingsDTO } from '../models/PortfolioBuildingsDTO';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class PortfoliobuildingsService {
    /**
     * Get the buildings of a portfolio
     * Returns the markers of the portfolio's buildings and the buildings without a marker
     * @param id
     * @returns PortfolioBuildingsDTO Success
     * @throws ApiError
     */
    public static getPortfolioBuildingsEndpoint(
        id: string,
    ): CancelablePromise<PortfolioBuildingsDTO> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/portfoliobuildings/{id}',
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
