// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Domain.Models;

namespace Gaeco.MapViewer.Domain.Tests.Shared.Helpers;

/// <summary>
/// Helper methods for domain testing, focusing on coordinate validation and test data.
/// </summary>
public static class DomainTestHelpers
{
    // Geographic coordinate constants for testing
    public const double MinLatitude = -90.0;
    public const double MaxLatitude = 90.0;
    public const double MinLongitude = -180.0;
    public const double MaxLongitude = 180.0;

    // Common test coordinates
    public static class TestCoordinates
    {
        public static readonly (double Lat, double Lon) Berlin = (52.5200, 13.4050);
        public static readonly (double Lat, double Lon) NewYork = (40.7128, -74.0060);
        public static readonly (double Lat, double Lon) Tokyo = (35.6762, 139.6503);
        public static readonly (double Lat, double Lon) Sydney = (-33.8688, 151.2093);
        public static readonly (double Lat, double Lon) NorthPole = (90.0, 0.0);
        public static readonly (double Lat, double Lon) SouthPole = (-90.0, 0.0);
        public static readonly (double Lat, double Lon) PrimeMeridian = (0.0, 0.0);
        public static readonly (double Lat, double Lon) DateLine = (0.0, 180.0);
        public static readonly (double Lat, double Lon) DateLineWest = (0.0, -180.0);
    }

    // Test data for building types
    public static class BuildingTypes
    {
        public static readonly string[] ValidTypes = { "Office", "Residential", "Commercial", "Industrial", "Educational", "Hospital", "Warehouse" };
        public const string DefaultType = "Office";
    }

    // Test data for building names
    public static class BuildingNames
    {
        public const string DefaultName = "Test Building";
        public const string LongName = "This is a very long building name that approaches the maximum length limit for testing purposes";
        public const string MinimalName = "A";
        public const string UnicodeBuilding = "测试建筑物";
        public const string EmojiBuildingName = "Office 🏢";
    }

    /// <summary>
    /// Validates if latitude is within valid geographic bounds.
    /// </summary>
    public static bool IsValidLatitude(double latitude) => 
        latitude >= MinLatitude && latitude <= MaxLatitude;

    /// <summary>
    /// Validates if longitude is within valid geographic bounds.
    /// </summary>
    public static bool IsValidLongitude(double longitude) => 
        longitude >= MinLongitude && longitude <= MaxLongitude;

    /// <summary>
    /// Validates if coordinates are within valid geographic bounds.
    /// </summary>
    public static bool AreValidCoordinates(double latitude, double longitude) =>
        IsValidLatitude(latitude) && IsValidLongitude(longitude);

    /// <summary>
    /// Gets extreme latitude values for boundary testing.
    /// </summary>
    public static IEnumerable<double> GetExtremeLatitudes()
    {
        yield return MinLatitude;
        yield return MaxLatitude;
        yield return 0.0;
        yield return -89.999;
        yield return 89.999;
    }

    /// <summary>
    /// Gets extreme longitude values for boundary testing.
    /// </summary>
    public static IEnumerable<double> GetExtremeLongitudes()
    {
        yield return MinLongitude;
        yield return MaxLongitude;
        yield return 0.0;
        yield return -179.999;
        yield return 179.999;
    }

    /// <summary>
    /// Gets invalid latitude values for testing error conditions.
    /// </summary>
    public static IEnumerable<double> GetInvalidLatitudes()
    {
        yield return -90.1;
        yield return 90.1;
        yield return -180.0;
        yield return 180.0;
        yield return double.NaN;
        yield return double.PositiveInfinity;
        yield return double.NegativeInfinity;
    }

    /// <summary>
    /// Gets invalid longitude values for testing error conditions.
    /// </summary>
    public static IEnumerable<double> GetInvalidLongitudes()
    {
        yield return -180.1;
        yield return 180.1;
        yield return -200.0;
        yield return 200.0;
        yield return double.NaN;
        yield return double.PositiveInfinity;
        yield return double.NegativeInfinity;
    }

    /// <summary>
    /// Creates a valid test Guid for consistent testing.
    /// </summary>
    public static Guid CreateTestId() => Guid.Parse("12345678-1234-1234-1234-123456789012");

    /// <summary>
    /// Creates a sequence of test IDs for multi-entity testing.
    /// </summary>
    public static IEnumerable<Guid> CreateTestIds(int count)
    {
        for (int i = 0; i < count; i++)
        {
            yield return Guid.Parse($"12345678-1234-1234-1234-{i:D12}");
        }
    }

    /// <summary>
    /// Creates a test DateTime for consistent testing.
    /// </summary>
    public static DateTime CreateTestDateTime() => new DateTime(2024, 1, 15, 10, 30, 0, DateTimeKind.Utc);

    /// <summary>
    /// Generates a string of specified length for testing string length limits.
    /// </summary>
    public static string GenerateStringOfLength(int length, char fillChar = 'A')
    {
        return new string(fillChar, length);
    }

    /// <summary>
    /// Checks if two doubles are approximately equal (for coordinate comparison).
    /// </summary>
    public static bool AreApproximatelyEqual(double a, double b, double tolerance = 0.0001)
    {
        return Math.Abs(a - b) < tolerance;
    }

    /// <summary>
    /// Validates that a BuildingLocation has all required properties set to non-null/valid values.
    /// </summary>
    public static bool IsValidBuildingLocation(BuildingLocation building)
    {
        return building != null &&
               !string.IsNullOrEmpty(building.Id) &&
               !string.IsNullOrEmpty(building.Name) &&
               !string.IsNullOrEmpty(building.Type) &&
               AreValidCoordinates(building.Latitude, building.Longitude) &&
               building.UpdatedAt != default;
    }
}