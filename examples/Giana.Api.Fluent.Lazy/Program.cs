using Giana.Api.Analysis.Ranking;
using Giana.Api.Core.Fluent;
using Giana.Api.Load;
using System;

string gitExePath =
  OperatingSystem.IsWindows()
    ? @"C:\Program Files\Git\bin\git.exe"
    : "/usr/bin/git";
const string gitRepository = "https://github.com/dotnet/wpf.git";

var since = new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc);
var begin = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc);
var end = new DateTime(2025, 05, 31, 0, 0, 0, DateTimeKind.Utc);

var repo = await GitRepository.CreateAsync(gitExePath, gitRepository);

var lazyRecords = repo.LogLazy(since);

lazyRecords = lazyRecords
  .TimeRange().In(begin, end)
  .Rename().Author("Thomas Goulet", "ThomasGoulet73")
  .BuildLazy();

var records = await lazyRecords.ValueAsync;

var authorRanking = AuthorRankingCalculations.CreateAuthorRankingSorted(records);
AuthorRankingActions.WriteAsCsv(authorRanking, Console.Out);

repo.Dispose();
