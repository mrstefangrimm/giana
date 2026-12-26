using FluentAssertions;
using Giana.Api.Core.Fluent;

namespace Giana.Api.Core.Tests;

public class FluentCombinedTest : FluentTestBase
{
  [Fact]
  public void TimeRange_Elements_ReturnsSecondCommitElements()
    => TestRecords
    .TimeRange().In(DateTime.Parse("2024-12-20T19:35:00Z", Fmt), DateTime.Parse("2024-12-21T18:00:00Z", Fmt))
    .Elements().In(4, 2)
    .Build()
    .Should().Contain(x => x.Message == "Second commit.")
    .And.NotContain(x => x.Message != "Second commit.");

  [Fact]
  public void TimeRange_RenameAndExclude_ReturnsSecondCommitElements()
    => TestRecords
    .TimeRange()
    .In(DateTime.Parse("2024-12-20T19:35:00Z", Fmt), DateTime.Parse("2024-12-21T18:00:00Z", Fmt))
    .Rename().Author("John", "Joe")
    .Exclude().Author("John")
    .Build()
    .Should().Contain(x => x.Message == "Second commit.")
    .And.NotContain(x => x.Message != "Second commit.");

  [Fact]
  public void Include_Elements_ReturnsSecondCommitFirstElement()
    => TestRecords
    .Include().Commit("0002")
    .Elements().In(0, 1)
    .Build()
    .Should().HaveCount(1)
    .And.Contain(x => x.Name == "File0A.cs");
}