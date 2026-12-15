// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using System.Security.Claims;
using Gaeco.Access.Projection;

namespace Gaeco.MapViewer.Api.Services;

/// <summary>The AccessService user group ids of the current user.</summary>
public interface ICurrentUserGroups
{
    /// <summary>The ids of the user's groups that the access projection knows.</summary>
    Task<IReadOnlyList<Guid>> GetAsync(CancellationToken cancellationToken);
}

/// <summary>Reads the user's groups from the <c>groups</c> claim of the token, once per request.</summary>
public sealed class CurrentUserGroups(IHttpContextAccessor http, IAccessCatalog access) : ICurrentUserGroups
{
    /// <summary>The claim the platform's token mapper writes the group paths into.</summary>
    public const string GroupsClaim = "groups";

    private IReadOnlyList<Guid>? _ids;

    /// <inheritdoc />
    public async Task<IReadOnlyList<Guid>> GetAsync(CancellationToken cancellationToken)
    {
        if (_ids is not null)
            return _ids;

        var claims = http.HttpContext?.User.FindAll(GroupsClaim).Select(c => c.Value).ToList() ?? [];
        _ids = claims.Count == 0 ? [] : await access.ResolveUserGroupIdsAsync(claims, cancellationToken);
        return _ids;
    }
}
