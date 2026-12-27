using FluentAssertions;

namespace Giana.Api.Core.Tests;

public class CalculationsExtractPathTest
{
  [Theory]
  [InlineData("src/api/Giana.Api.csproj", "src/api")]
  [InlineData("Folder1/Folder1.csproj", "Folder1")]
  [InlineData("Readme.md", "")]
  [InlineData("/Readme.md", "")]
  [InlineData("", "")]
  public void ExtractPath_ReturnsDirectoryPath(string input, string expected)
    => Calculations.ExtractPath(input).Should().Be(expected);

  [Fact]
  public void ExtractPath_Null_ThrowsArgumentNullException()
    => ((Action)(() => Calculations.ExtractPath(null!))).Should().Throw<ArgumentNullException>();
}
