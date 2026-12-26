using FluentAssertions;

namespace Giana.Api.Core.Tests;

public class CalculationsTimeRangeTest : CalculationsTestBase
{
  [Fact]
  public void WithTimeRange_BeginMinEndMax_ReturnsAllRecords()
    => TestRecords.WithTimeRange(DateTime.MinValue, DateTime.MaxValue).Should().HaveCount(TestRecords.Count);

  [Fact]
  public void WithTimeRange_BeginMinEndWithinRecords_ReturnsAllUntilEnd()
    => TestRecords.WithTimeRange(DateTime.MinValue, DateTime.Parse("2024-12-21T11:00:00Z", Fmt))
    .Should().Contain(item => item.Commit == "0001" || item.Commit == "0002")
    .And.NotContain(item => item.Commit == "0003");
}