// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using System.Reflection;
using Gaeco.Access.Projection;
using Gaeco.Access.Projection.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gaeco.MapViewer.Infrastructure.Tests.Shared.Builders;

/// <summary>
/// Rows of the projection packages for the in-memory database. Only the packages write them, so their
/// setters are internal and the rows are filled by reflection.
/// </summary>
public static class ProjectedRows
{
    /// <summary>Adds a rights row: the group may read <paramref name="property"/> of the classification in the use case.</summary>
    public static void AddRights(
        this DbContext context, Guid useCaseId, Guid userGroupId, string classification, string property = "Name") =>
        Add(context, new ProjectedClassificationRights(), new Dictionary<string, object>
        {
            [nameof(ProjectedClassificationRights.UseCaseId)] = useCaseId,
            [nameof(ProjectedClassificationRights.UserGroupId)] = userGroupId,
            [nameof(ProjectedClassificationRights.ClassificationIdentifier)] = classification,
            [nameof(ProjectedClassificationRights.Properties)] =
                (IReadOnlyList<PropertyAccessRight>)[new PropertyAccessRight(property, "Read")],
            [nameof(ProjectedClassificationRights.UpdatedAt)] = DateTimeOffset.UtcNow,
        });

    /// <summary>Fills the row's properties, and its shadow properties (content hash, generation) with defaults.</summary>
    private static void Add<T>(DbContext context, T row, Dictionary<string, object> values) where T : class
    {
        foreach (var (name, value) in values)
            typeof(T).GetProperty(name, BindingFlags.Public | BindingFlags.Instance)!.SetValue(row, value);
        var entry = context.Add(row);
        foreach (var property in entry.Properties.Where(p => p.Metadata.IsShadowProperty()))
            property.CurrentValue ??= property.Metadata.ClrType == typeof(string) ? string.Empty : Activator.CreateInstance(property.Metadata.ClrType);
    }
}
