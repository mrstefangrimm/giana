using FluentAssertions;
using Giana.Api.Core.Fluent;

namespace Giana.Api.Core.Tests;

public class FluentTimeRangeTest : FluentTestBase
{
  [Fact]
  public void TimeRange_BeginMinEndMax_ReturnsAllRecords()
    => TestRecords
    .TimeRange()
    .In(DateTime.MinValue, DateTime.MaxValue)
    .Build()
    .Should().HaveCount(TestRecords.Count);

  [Fact]
  public void TimeRange_BeginMinEndWithinRecords_ReturnsAllUntilEnd()
    => TestRecords
    .TimeRange()
    .In(DateTime.MinValue, DateTime.Parse("2024-12-21T11:00:00Z", Fmt))
    .Build()
    .Should().Contain(item => item.Commit == "0001" || item.Commit == "0002")
    .And.NotContain(item => item.Commit == "0003");

  [Fact]
  public void TimeRange_FirstAndThirdCommit_ReturnsExpectedElements()
    => TestRecords
    .TimeRange()
    .In(DateTime.MinValue, DateTime.Parse("2024-12-20T19:35:00Z", Fmt))
    .And(DateTime.Parse("2024-12-22T18:00:00Z", Fmt), DateTime.MaxValue)
    .Build()
    .Should().Contain(item => item.Commit == "0001" || item.Commit == "0003")
    .And.NotContain(item => item.Commit == "0002");
}