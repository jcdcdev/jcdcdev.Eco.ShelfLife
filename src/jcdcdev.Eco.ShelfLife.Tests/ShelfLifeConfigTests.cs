using Xunit;

namespace jcdcdev.Eco.ShelfLife.Tests;

public class ShelfLifeConfigTests
{
    public static IEnumerable<object[]> ExpectedShelfLifeValues()
    {
        yield return ["IceboxObject", 1.6f];
        yield return ["RefrigeratorObject", 1.9f];
        yield return ["IndustrialRefrigeratorObject", 2.4f];
        yield return ["StorageSiloObject", 1.6f];
        yield return ["PoweredStorageSiloObject", 2.4f];
        yield return ["SeedBankObject", 4.0f];
        yield return ["WoodenSeedBoxObject", 1.5f];
    }

    [Theory]
    [MemberData(nameof(ExpectedShelfLifeValues))]
    public void GetShelfLife_ReturnsConfiguredValueForObject(string objectName, float expected)
    {
        var config = new ShelfLifeConfig();

        Assert.Equal(expected, config.GetShelfLife(objectName));
    }

    [Theory]
    [MemberData(nameof(ExpectedShelfLifeValues))]
    public void GetShelfLife_ReturnsUpdatedValueForObject(string objectName, float expected)
    {
        var config = new ShelfLifeConfig();
        var propertyName = objectName.Replace("Object", string.Empty);
        typeof(ShelfLifeConfig).GetProperty(propertyName)!.SetValue(config, expected + 1.5f);

        Assert.Equal(expected + 1.5f, config.GetShelfLife(objectName));
    }

    [Fact]
    public void ObjectNames_MatchesExpectedObjects()
    {
        var expected = ExpectedShelfLifeValues().Select(row => (string)row[0]).ToArray();

        Assert.Equal(expected, ShelfLifeConfig.ObjectNames.ToArray());
    }

    [Fact]
    public void GetShelfLife_ThrowsForUnknownObject()
    {
        var config = new ShelfLifeConfig();

        Assert.Throws<ArgumentOutOfRangeException>(() => config.GetShelfLife("UnknownObject"));
    }

    [Theory]
    [InlineData(1.0f, true)]
    [InlineData(1.6f, true)]
    [InlineData(0.99f, false)]
    [InlineData(-1f, false)]
    [InlineData(float.NaN, false)]
    [InlineData(float.PositiveInfinity, false)]
    [InlineData(float.NegativeInfinity, false)]
    public void IsValidShelfLife_ValidatesMultiplier(float value, bool expected)
    {
        Assert.Equal(expected, ShelfLifeConfig.IsValidShelfLife(value));
    }
}
