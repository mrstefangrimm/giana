using Giana.Api.Analysis;
using Giana.Api.Core;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;

namespace Giana.App.Shared.Tests;

public class AppSharedTestBase
{
  protected static readonly IFormatProvider Fmt = new CultureInfo("en-US");
  protected readonly IImmutableList<GitLogRecord> TestRecords;
  protected readonly IImmutableList<string> ActiveNames;
  protected readonly IImmutableDictionary<string, (string[], Action<ExecutionContext>)> TestAnalyzers;

  protected AppSharedTestBase()
  {
    TestRecords = GitLogData().ToImmutableList();
    TestAnalyzers = GetTestAnalyzers().ToImmutableDictionary();
    ActiveNames = new List<string>(
      [
      "Readme.md",
      "Folder1/Folder1.csproj",
      "Folder1/File1A.cs",
      "Folder2/Folder2.csproj",
      "Folder2/Folder21/File21A.cs",
      "Folder2/Folder21/File21B.cs",
      "Properties/launchSettings.json"
    ]).ToImmutableList();
  }

  /// <summary>
  /// commit 0001 by Joe, 2024-12-20
  ///   Readme.md
  ///   Folder1/Folder1.csproj
  ///   Folder1/File1A.cs
  ///   Folder2/Folder2.csproj
  ///   Folder2/Folder21/File21A.cs
  ///   Folder2/Folder21/File21B.cs
  ///
  /// commit 0002 by Anna, 2024-12-21
  ///   Readme.md
  ///   Contribute.md
  ///   Properties/launchSettings.json
  /// 
  ///  commit 0003 by Joe, 2025-02-01
  ///    Readme.md
  ///    Contribute.md
  ///    Folder1/File1A.cs
  /// </summary>
  /// <returns></returns>
  private static IEnumerable<GitLogRecord> GitLogData()
  {
    yield return new GitLogRecord("Gina", "Readme.md", "0001", "Joe", "First commit.", DateTime.Parse("2024-12-20T19:35:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Folder1/Folder1.csproj", "0001", "Joe", "First commit.", DateTime.Parse("2024-12-20T19:35:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Folder1/File1A.cs", "0001", "Joe", "First commit.", DateTime.Parse("2024-12-20T19:35:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Folder2/Folder2.csproj", "0001", "Joe", "First commit.", DateTime.Parse("2024-12-20T19:35:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Folder2/Folder21/File21A.cs", "0001", "Joe", "First commit.", DateTime.Parse("2024-12-20T19:35:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Folder2/Folder21/File21B.cs", "0001", "Joe", "First commit.", DateTime.Parse("2024-12-20T19:35:00Z", Fmt));

    yield return new GitLogRecord("Gina", "Readme.md", "0002", "Anna", "Second commit.", DateTime.Parse("2024-12-21T18:00:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Contribute.md", "0002", "Anna", "Second commit.", DateTime.Parse("2024-12-21T18:00:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Properties/launchSettings.json", "0002", "Anna", "Second commit.", DateTime.Parse("2024-12-21T18:00:00Z", Fmt));

    yield return new GitLogRecord("Gina", "Readme.md", "0003", "Joe", "Third commit.", DateTime.Parse("2025-02-01T10:00:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Contribute.md", "0003", "Joe", "Third commit.", DateTime.Parse("2025-02-01T10:00:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Folder1/File1A.cs", "0003", "Joe", "Third commit.", DateTime.Parse("2025-02-01T10:00:00Z", Fmt));
  }

  private static IDictionary<string, (string[], Action<ExecutionContext>)> GetTestAnalyzers()
  {
    return new Dictionary<string, (string[], Action<ExecutionContext>)>()
    { { "test-analysis", (["csv"], TestAnalyzerActions.Execute)} };
  }
}
