using System.Globalization;
using Xunit;

namespace jcdcdev.Eco.ShelfLife.Tests;

public class ShelfLifeCodeGeneratorTests
{
    [Fact]
    public void FormatValue_UsesInvariantCulture()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            Assert.Equal("1.6", ShelfLifeCodeGenerator.FormatValue(1.6f));
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void BuildSource_UsesInvariantDecimalSeparator()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            var source = ShelfLifeCodeGenerator.BuildSource("IceboxObject", 1.6f);

            Assert.Contains("storage.ShelfLifeMultiplier = 1.6f;", source);
            Assert.DoesNotContain("1,6", source);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void BuildSource_PreservesPrecision()
    {
        var source = ShelfLifeCodeGenerator.BuildSource("IceboxObject", 1.604f);

        Assert.Contains("storage.ShelfLifeMultiplier = 1.604f;", source);
    }

    [Fact]
    public void BuildSource_IncludesNullGuard()
    {
        var source = ShelfLifeCodeGenerator.BuildSource("IceboxObject", 1.6f);

        Assert.Contains("if (storage is null)", source);
        Assert.Contains("public partial class IceboxObject", source);
        Assert.Contains("this.GetComponent<PublicStorageComponent>()", source);
    }
}
