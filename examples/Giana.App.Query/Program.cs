using Giana.App.Shared;
using System;

string gitExePath =
  OperatingSystem.IsWindows()
    ? @"C:\Program Files\Git\bin\git.exe"
    : "/usr/bin/git";

// branch#url (main branch would be used if branch is not specified).
const string gitRepository = "main#https://github.com/dotnet/wpf.git";

var since = new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc);
var begin = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc);
var end = new DateTime(2025, 05, 31, 0, 0, 0, DateTimeKind.Utc);

var query = new Query
{
  Sources = [gitRepository],
  Analyzer = "author-ranking",
  OutputFormat = "csv",
  Renames = [new Author { To = "Thomas Goulet", From = "ThomasGoulet73" }],
  TimeRanges = [new TimePeriod { Begin = begin, End = end }],
  CommitsSince = since
};

var routine = query.CreateRoutine();

await routine.ExecuteAsync(gitExePath, Console.Out, TimeSpan.FromSeconds(60));


