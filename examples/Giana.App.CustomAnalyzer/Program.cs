using Giana.App.Shared;
using System;

string gitExePath =
  OperatingSystem.IsWindows()
    ? @"C:\Program Files\Git\bin\git.exe"
    : "/usr/bin/git";
const string gitRepository = "https://github.com/dotnet/wpf.git";

var since = new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc);
var begin = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc);
var end = new DateTime(2025, 05, 31, 0, 0, 0, DateTimeKind.Utc);

var query = new Query
{
  Sources = [gitRepository],
  Analyzer = "custom-analysis",
  OutputFormat = "html",
  TimeRanges = [new TimePeriod { Begin = begin, End = end }],
  CommitsSince = since
};

var analyzers = Calculations.GetDefaultAnalyzers();
analyzers = analyzers.WithCustomAnalyzers("Giana.App.CustomAnalyzer");

var routine = query.CreateRoutine(analyzers);

await routine.ExecuteAsync(gitExePath, Console.Out, TimeSpan.FromSeconds(60));
