using Giana.Api.Core;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;

namespace Giana.Api.Analysis.Activity;

public static class AuthorActivityCalculations
{
  public static IImmutableList<string> CreateActivityChartAsCsv(this IImmutableList<GitLogRecord> records)
  {
    ArgumentNullException.ThrowIfNull(records);

    if (records.Count == 0)
    {
      return ImmutableList<string>.Empty;
    }

    var authorFileTouches = new Dictionary<(string Author, string YearAndWeek), int>();
    DateTime firstCommitDate = records[0].Date;
    DateTime lastCommitDate = records[0].Date;

    foreach (var item in records)
    {
      if (item.Date < firstCommitDate) firstCommitDate = item.Date;
      if (item.Date > lastCommitDate) lastCommitDate = item.Date;

      var yearAndWeek = FormatIsoYearAndWeek(item.Date);
      var key = (item.Author, yearAndWeek);
      authorFileTouches[key] = authorFileTouches.GetValueOrDefault(key) + 1;
    }

    var listOfWeeks = CreateListOfWeeks(firstCommitDate, lastCommitDate);

    var authors = records
      .Select(rec => rec.Author)
      .Distinct(StringComparer.Ordinal)
      .OrderBy(author => author, StringComparer.OrdinalIgnoreCase)
      .ToImmutableList();

    return CreateChartDataGrid(authors, listOfWeeks, authorFileTouches);
  }

  public static IImmutableList<string> CreateListOfWeeks(DateTime begin, DateTime end)
  {
    ArgumentOutOfRangeException.ThrowIfGreaterThan(begin, end);

    var listOfWeeks = new List<string>();
    var seen = new HashSet<string>(StringComparer.Ordinal);

    DateTime endDate = end.Date;
    for (DateTime dt = begin.Date; dt <= endDate; dt = dt.AddDays(1))
    {
      string yearAndWeek = FormatIsoYearAndWeek(dt);
      if (seen.Add(yearAndWeek))
      {
        listOfWeeks.Add(yearAndWeek);
      }
    }

    return listOfWeeks.ToImmutableList();
  }

  private static IImmutableList<string> CreateChartDataGrid(
    IImmutableList<string> authors,
    IImmutableList<string> yearAndWeeks,
    Dictionary<(string Author, string YearAndWeek), int> fileTouches)
  {
    var chart = ImmutableList.CreateBuilder<string>();
    chart.Add("," + string.Join(",", yearAndWeeks));

    var rowCells = new string[yearAndWeeks.Count];
    foreach (var author in authors)
    {
      for (int i = 0; i < yearAndWeeks.Count; i++)
      {
        rowCells[i] = fileTouches.TryGetValue((author, yearAndWeeks[i]), out int count)
          ? count.ToString(CultureInfo.InvariantCulture)
          : "0";
      }
      chart.Add($"{author},{string.Join(",", rowCells)}");
    }

    return chart.ToImmutable();
  }

  private static string FormatIsoYearAndWeek(DateTime date)
    => $"{ISOWeek.GetYear(date)}-{ISOWeek.GetWeekOfYear(date):00}";
}
