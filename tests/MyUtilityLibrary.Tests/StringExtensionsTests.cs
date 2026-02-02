using Xunit;

namespace MyUtilityLibrary.Tests;

public class StringExtensionsTests
{
    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("   ", true)]
    [InlineData("hello", false)]
    [InlineData("  hello  ", false)]
    public void IsNullOrWhiteSpace_ShouldReturnCorrectResult(string? input, bool expected)
    {
        var result = input.IsNullOrWhiteSpace();
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("hello", "Hello")]
    [InlineData("HELLO", "Hello")]
    [InlineData("h", "H")]
    [InlineData("", "")]
    [InlineData(null, null)]
    public void ToTitleCase_ShouldCapitalizeFirstLetter(string? input, string? expected)
    {
        var result = input.ToTitleCase();
        Assert.Equal(expected, result);
    }
}
