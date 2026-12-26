using System;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;

namespace Giana.Api.Core;

public static class Calculations
{
  public static ImmutableList<GitLogRecord> IncludeAuthor(this IImmutableList<GitLogRecord> records, string author)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(author);

    return records.Where(x => x.Author == author).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> IncludeAuthor(this IImmutableList<GitLogRecord> records, Regex author)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(author);

    return records.Where(x => author.IsMatch(x.Author)).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> ExcludeAuthor(this IImmutableList<GitLogRecord> records, string author)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(author);

    var excluded = records.Where(x => x.Author == author);
    return records.Except(excluded).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> ExcludeAuthor(this IImmutableList<GitLogRecord> records, Regex author)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(author);

    var excluded = records.Where(x => author.IsMatch(x.Author));
    return records.Except(excluded).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> RenameAuthor(this IImmutableList<GitLogRecord> records, string toAuthor, string fromAuthor)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(toAuthor);
    ArgumentNullException.ThrowIfNull(fromAuthor);

    return records.Select(rec
      => new GitLogRecord(
        Author: rec.Author == fromAuthor ? toAuthor : rec.Author,
        RepoName: rec.RepoName,
        Commit: rec.Commit,
        Date: rec.Date,
        Message: rec.Message,
        Name: rec.Name)).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> IncludeName(this IImmutableList<GitLogRecord> records, string name)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(name);

    return IncludeName(records, new Regex(name));
  }

  public static ImmutableList<GitLogRecord> IncludeName(this IImmutableList<GitLogRecord> records, Regex name)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(name);

    return records.Where(x => name.IsMatch(x.Name)).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> ExcludeName(this IImmutableList<GitLogRecord> records, string name)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(name);

    return ExcludeName(records, new Regex(name));
  }

  public static ImmutableList<GitLogRecord> ExcludeName(this IImmutableList<GitLogRecord> records, Regex name)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(name);

    var excluded = records.Where(x => name.IsMatch(x.Name));
    return records.Except(excluded).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> IncludeMessage(this IImmutableList<GitLogRecord> records, string message)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(message);

    return IncludeMessage(records, new Regex(message));
  }

  public static ImmutableList<GitLogRecord> IncludeMessage(this IImmutableList<GitLogRecord> records, Regex message)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(message);

    return records.Where(x => message.IsMatch(x.Message)).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> ExcludeMessage(this IImmutableList<GitLogRecord> records, string message)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(message);

    return ExcludeMessage(records, new Regex(message));
  }

  public static ImmutableList<GitLogRecord> ExcludeMessage(this IImmutableList<GitLogRecord> records, Regex message)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(message);

    var excluded = records.Where(x => message.IsMatch(x.Message));
    return records.Except(excluded).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> IncludeCommit(this IImmutableList<GitLogRecord> records, string commit)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(commit);

    return records.Where(x => x.Commit == commit).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> IncludeCommit(this IImmutableList<GitLogRecord> records, Regex commit)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(commit);

    return records.Where(x => commit.IsMatch(x.Commit)).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> ExcludeCommit(this IImmutableList<GitLogRecord> records, string commit)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(commit);

    var excluded = records.Where(x => x.Commit == commit);
    return records.Except(excluded).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> ExcludeCommit(this IImmutableList<GitLogRecord> records, Regex commit)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentNullException.ThrowIfNull(commit);

    var excluded = records.Where(x => commit.IsMatch(x.Commit));
    return records.Except(excluded).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> WithTimeRange(this IImmutableList<GitLogRecord> records, DateTime begin, DateTime end)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentOutOfRangeException.ThrowIfGreaterThan(begin, end);

    return records.Where(item => begin <= item.Date && item.Date <= end).ToImmutableList();
  }

  public static ImmutableList<GitLogRecord> WithElements(this IImmutableList<GitLogRecord> records, int startPosition, int count)
  {
    ArgumentNullException.ThrowIfNull(records);
    ArgumentOutOfRangeException.ThrowIfNegative(startPosition);
    ArgumentOutOfRangeException.ThrowIfNegative(count);

    return records.Skip(startPosition).Take(count).ToImmutableList();
  }

  public static string ExtractPath(string nameFromGitLog)
  {
    ArgumentNullException.ThrowIfNull(nameFromGitLog);

    int index = nameFromGitLog.LastIndexOf('/');
    return index > 0 ? nameFromGitLog.Substring(0, index) : string.Empty;
  }
}
