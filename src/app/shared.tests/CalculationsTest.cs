using FluentAssertions;
using System;
using System.Linq;
using static Giana.App.Shared.Calculations;

namespace Giana.App.Shared.Tests;

public class CalculationsTest : AppSharedTestBase
{
  [Fact]
  public void Name_WithDefaultParameter_ThisMethodIsReturned()
  {
    var name = Name();
    Assert.Equal("Name_WithDefaultParameter_ThisMethodIsReturned", name);
  }

  [Fact]
  public void CreateRoutine_WhenSourcesOrAnalyzerOrOutputFormatIsNull_ArgumentNullExceptionIsThrown()
  {
    var query = new Query();

    Assert.Throws<ArgumentNullException>(() => query.CreateRoutine());

    query.Sources = ["https://test"];
    Assert.Throws<ArgumentNullException>(() => query.CreateRoutine());

    query.Analyzer = "file-ranking";
    Assert.Throws<ArgumentNullException>(() => query.CreateRoutine());

    query.OutputFormat = "csv";
    Assert.NotNull(query.CreateRoutine());
  }

  [Fact]
  public void CreateRoutine_TimeRangesAreUsed_ThenResultsAreFilteredByTimeRanges()
  {
    var query = new Query();
    query.Sources = ["https://test"];
    query.Analyzer = "file-ranking";
    query.OutputFormat = "csv";
    query.TimeRanges = [
      new TimePeriod()
      {
        Begin = DateTime.Parse("2024-12-20T18:00:00Z", Fmt), End =  DateTime.Parse("2024-12-20T20:00:00Z", Fmt)
      },
      new TimePeriod()
      {
        Begin = DateTime.Parse("2025-02-01T00:00:00Z", Fmt), End =  DateTime.Parse("2025-02-10T10:00:00Z", Fmt)
      }];

    var routine = query.CreateRoutine();

    var result = TestRecords.Where(x => routine.TimeRanges.Any(tp => tp.Begin <= x.Date && x.Date <= tp.End)).ToArray();

    result
      .Should()
      .Contain(x => x.Commit == "0001" || x.Commit == "0003")
      .And
      .NotContain(x => x.Commit == "0002");
  }

  [Fact]
  public void CreateRoutine_CommitsFromIsUsed_ThenResultsAreFilteredByCommitsFrom()
  {
    var query = new Query();
    query.Sources = ["https://test"];
    query.Analyzer = "file-ranking";
    query.OutputFormat = "csv";
    query.CommitsSince = DateTime.Parse("2024-12-21T10:00:00Z", Fmt);

    var routine = query.CreateRoutine();

    var result = TestRecords.Where(x => x.Date > routine.CommitsSince).ToArray();

    result
      .Should()
      .Contain(x => x.Commit == "0002" || x.Commit == "0003")
      .And
      .NotContain(x => x.Commit == "0001");
  }

  [Fact]
  public void CreateRoutine_WithCustomAnalyzerNull_ArgumentNullExceptionIsThrown()
  {
    var query = new Query
    {
      Sources = ["https://test"],
      Analyzer = "test-analysis",
      OutputFormat = "csv"
    };

    Assert.Throws<ArgumentNullException>(() => query.CreateRoutine(null));
  }

  [Fact]
  public void CreateRoutine_WithUnknownCustomAnalyzer_InvalidOperationExceptionIsThrown()
  {
    var query = new Query
    {
      Sources = ["https://test"],
      Analyzer = "I-want-this-analysis",
      OutputFormat = "csv"
    };

    Assert.Throws<InvalidOperationException>(() => query.CreateRoutine(TestAnalyzers));
  }

  [Fact]
  public void CreateRoutine_WithUnknownOutputFormat_InvalidOperationExceptionIsThrown()
  {
    var query = new Query
    {
      Sources = ["https://test"],
      Analyzer = "test-analysis",
      OutputFormat = "yml"
    };

    Assert.Throws<InvalidOperationException>(() => query.CreateRoutine(TestAnalyzers));
  }

  [Fact]
  public void CreateRoutine_WithScopedRegexOptionsInIncludes_DoesNotLeakAcrossAlternation()
  {
    var query = new Query
    {
      Sources = ["https://test"],
      Analyzer = "file-ranking",
      OutputFormat = "csv",
      Includes = new Reduction
      {
        Names = ["(?i)^readme\\.md$", "^folder1/.*"]
      }
    };

    var routine = query.CreateRoutine();
    var reduction = routine.Reductions.Single();
    var result = reduction.Invoke(TestRecords, reduction.Argument);

    result.Should().Contain(x => x.Name == "Readme.md")
      .And.NotContain(x => x.Name.StartsWith("Folder1/"));
  }
}
