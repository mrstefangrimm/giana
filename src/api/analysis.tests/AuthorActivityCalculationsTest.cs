using Giana.Api.Analysis.Activity;
using Giana.Api.Core;
using System.Collections.Immutable;

namespace Giana.Api.Analysis.Tests;

public class AuthorActivityCalculationsTest : CalculationsTestBase
{
  [Fact]
  public void CreateActivityChartAsCsv_WithTestRecords_CsvLinesAreReturned()
  {
    var lines = TestRecords.CreateActivityChartAsCsv();
    Assert.Equal("2024-51", lines.First().Split(',').Second());
    Assert.Equal("2025-05", lines.First().Split(',').Last());
    Assert.Equal("Anna", lines.Second().Split(',').First());
    Assert.Equal("3", lines.Second().Split(',').Second());
    Assert.Equal("0", lines.Second().Split(',').Last());
    Assert.Equal("Joe", lines.Third().Split(',').First());
    Assert.Equal("6", lines.Third().Split(',').Second());
    Assert.Equal("3", lines.Third().Split(',').Last());
  }

  [Fact]
  public void CreateActivityChartAsCsv_EmptyRecords_ReturnsEmptyList()
  {
    var lines = ImmutableList<GitLogRecord>.Empty.CreateActivityChartAsCsv();
    Assert.Empty(lines);
  }

  [Fact]
  public void CreateActivityChartAsCsv_YearBoundaryCommit_UsesIsoYear()
  {
    // 2024-12-30 (Monday) belongs to ISO week 2025-01.
    var records = ImmutableList.Create(
      new GitLogRecord("Repo", "File.cs", "0001", "Joe", "c1", new DateTime(2024, 12, 30, 10, 0, 0, DateTimeKind.Utc)));

    var lines = records.CreateActivityChartAsCsv();

    Assert.Equal(2, lines.Count);
    Assert.Equal(",2025-01", lines[0]);
    Assert.Equal("Joe,1", lines[1]);
  }

  [Fact]
  public void CreateListOfWeeks_SameBeginAndEnd_ReturnsSingleWeek()
  {
    var date = new DateTime(2024, 12, 30, 10, 0, 0, DateTimeKind.Utc);
    var weeks = AuthorActivityCalculations.CreateListOfWeeks(date, date);

    Assert.Single(weeks);
    Assert.Equal("2025-01", weeks[0]);
  }

  [Fact]
  public void CreateListOfWeeks_WithYearChangeMondayToFriday_YearAndWeekNumberIsCorrect()
  {
    var weeks = AuthorActivityCalculations.CreateListOfWeeks(new DateTime(2025, 12, 22), new DateTime(2026, 1, 9));

    Assert.Equal(3, weeks.Count());
    Assert.Equal("2025-52", weeks[0]);
    Assert.Equal("2026-01", weeks[1]);
    Assert.Equal("2026-02", weeks[2]);
  }

  [Fact]
  public void CreateListOfWeeks_WithYearChangeThursdayToThursday_YearAndWeekNumberIsCorrect()
  {
    var weeks = AuthorActivityCalculations.CreateListOfWeeks(new DateTime(2025, 12, 25), new DateTime(2026, 1, 8));

    Assert.Equal(3, weeks.Count());
    Assert.Equal("2025-52", weeks[0]);
    Assert.Equal("2026-01", weeks[1]);
    Assert.Equal("2026-02", weeks[2]);
  }

  [Fact]
  public void CreateListOfWeeks_WithYearChangeFridayToSunday_YearAndWeekNumberIsCorrect()
  {
    var weeks = AuthorActivityCalculations.CreateListOfWeeks(new DateTime(2025, 12, 26), new DateTime(2026, 1, 10));

    Assert.Equal(3, weeks.Count());
    Assert.Equal("2025-52", weeks[0]);
    Assert.Equal("2026-01", weeks[1]);
    Assert.Equal("2026-02", weeks[2]);
  }
}
