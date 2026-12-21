using CicdLab.Web.Services;

namespace CicdLab.Tests;

public class CrNumberParserTests
{
    private readonly CrNumberParser _sut = new();

    [Theory]
    [InlineData("Fix login CR-12345", "CR-12345")]
    [InlineData("cr-987 hotfix", "CR-987")]
    [InlineData("[CR-100200] update", "CR-100200")]
    public void TryParse_ValidText_ReturnsNormalizedCr(string text, string expected)
    {
        Assert.True(_sut.TryParse(text, out var cr));
        Assert.Equal(expected, cr);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("no number here")]
    [InlineData("CR-12")]          // too short
    [InlineData("XCR-12345")]      // not a word boundary
    public void TryParse_InvalidText_ReturnsFalse(string? text)
    {
        Assert.False(_sut.TryParse(text, out var cr));
        Assert.Equal(string.Empty, cr);
    }
}
