using FluentAssertions;

namespace Giana.Api.Core.Tests;

public class CalculationsElementsTest : CalculationsTestBase
{
  [Fact]
  public void WithElements_Skip0Take9_ReturnsAllRecords()
    => TestRecords.WithElements(0, 9).Should().HaveCount(TestRecords.Count);

  [Fact]
  public void WithElements_Skip4Take2_ReturnsSecondCommitElements()
    => TestRecords.WithElements(4, 2)
    .Should().Contain(item => item.Message == "Second commit.")
    .And.NotContain(item => item.Message != "Second commit.");
}