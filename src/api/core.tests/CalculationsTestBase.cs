using System.Collections.Immutable;
using System.Globalization;

namespace Giana.Api.Core.Tests;

public class CalculationsTestBase
{
  protected static readonly IFormatProvider Fmt = new CultureInfo("en-US");
  protected readonly IImmutableList<GitLogRecord> TestRecords;

  protected CalculationsTestBase()
  {
    TestRecords = GitLogData().ToImmutableList();
  }

  protected static IEnumerable<GitLogRecord> GitLogData()
  {
    yield return new GitLogRecord("Gina", "File0A.cs", "0001", "Joe", "First commit.", DateTime.Parse("2024-12-20T19:35:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Folder1/File1A.cs", "0001", "Joe", "First commit.", DateTime.Parse("2024-12-20T19:35:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Folder2/Folder21/File21A.cs", "0001", "Joe", "First commit.", DateTime.Parse("2024-12-20T19:35:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Folder2/Folder21/File21B.cs", "0001", "Joe", "First commit.", DateTime.Parse("2024-12-20T19:35:00Z", Fmt));
    yield return new GitLogRecord("Gina", "File0A.cs", "0002", "Anna", "Second commit.", DateTime.Parse("2024-12-21T18:00:00Z", Fmt));
    yield return new GitLogRecord("Gina", "File0B.cs", "0002", "Anna", "Second commit.", DateTime.Parse("2024-12-21T18:00:00Z", Fmt));
    yield return new GitLogRecord("Gina", "File0A.cs", "0003", "Joe", "Third commit.", DateTime.Parse("2025-02-01T10:00:00Z", Fmt));
    yield return new GitLogRecord("Gina", "File0B.cs", "0003", "Joe", "Third commit.", DateTime.Parse("2025-02-01T10:00:00Z", Fmt));
    yield return new GitLogRecord("Gina", "Folder1/File1A.cs", "0003", "Joe", "Third commit.", DateTime.Parse("2025-02-01T10:00:00Z", Fmt));
  }
}