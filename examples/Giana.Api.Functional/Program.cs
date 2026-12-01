using Giana.Api.Analysis.Ranking;
using Giana.Api.Core;
using Giana.Api.Load;
using System;
using System.IO;

string gitExePath =
  OperatingSystem.IsWindows()
    ? @"C:\Program Files\Git\bin\git.exe"
    : "/usr/bin/git";
const string gitRepository = "https://github.com/dotnet/wpf.git";

var since = new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc);
var begin = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc);
var end = new DateTime(2025, 05, 31, 0, 0, 0, DateTimeKind.Utc);

string tempClone = await Actions.CreateCloneFromUriAsync(gitExePath, gitRepository);
string repoName = await Actions.RequestRepositoryNameAsync(gitExePath, tempClone);

var records = await Actions.RequestGitLogAsync(gitExePath, repoName, tempClone, since);

records = records.WithTimeRange(begin, end);
records = records.RenameAuthor("Thomas Goulet", "ThomasGoulet73");

var authorRanking = AuthorRankingCalculations.CreateAuthorRankingSorted(records);
AuthorRankingActions.WriteAsCsv(authorRanking, Console.Out);

Directory.Delete(tempClone, true);
