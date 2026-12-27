using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Giana.Api.Core.Fluent;

internal record Reduction(
  LazyRecords<GitLogRecord> LazyRecords,
  ICollection<Regex> IncludeNames,
  ICollection<string> IncludeCommits,
  ICollection<Regex> IncludeCommitRegexes,
  ICollection<string> IncludeAuthors,
  ICollection<Regex> IncludeAuthorRegexes,
  ICollection<Regex> IncludeMessages,
  ICollection<Regex> ExcludeNames,
  ICollection<string> ExcludeCommits,
  ICollection<Regex> ExcludeCommitRegexes,
  ICollection<string> ExcludeAuthors,
  ICollection<Regex> ExcludeAuthorRegexes,
  ICollection<Regex> ExcludeMessages,
  ICollection<(string To, string From)> RenameAuthors,
  ICollection<(DateTime Begin, DateTime End)> TimePeriods,
  ICollection<(int StartPosition, int Count)> Elements)
{
  public static Reduction CreateEmpty(IImmutableList<GitLogRecord> records)
  {
    return new Reduction(new LazyRecords<GitLogRecord>(records), [], [], [], [], [], [], [], [], [], [], [], [], [], [], []);
  }

  public static Reduction CreateEmpty(LazyRecords<GitLogRecord> lazyRecords)
  {
    return new Reduction(new LazyRecords<GitLogRecord>(lazyRecords), [], [], [], [], [], [], [], [], [], [], [], [], [], [], []);
  }
}

public interface IReductionBuilder
{
  ImmutableList<GitLogRecord> Build();
  Task<ImmutableList<GitLogRecord>> BuildAsync();
  LazyRecords<GitLogRecord> BuildLazy();
}

internal class ReductionBuilder : IReductionBuilder
{
  protected Reduction Query;

  public ImmutableList<GitLogRecord> Build()
  {
    IEnumerable<GitLogRecord> reducedList = Query.LazyRecords.Value
      .Where(item => Query.TimePeriods.Count == 0 || Query.TimePeriods.Any(tp => tp.Begin <= item.Date && item.Date <= tp.End));

    if (Query.RenameAuthors.Count > 0)
    {
      reducedList = reducedList.Select(rec =>
      {
        string author = rec.Author;
        foreach (var renameItem in Query.RenameAuthors)
        {
          if (author == renameItem.From)
          {
            author = renameItem.To;
          }
        }
        return author == rec.Author ? rec : rec with { Author = author };
      });
    }

    var includedNames = reducedList.Where(item =>
      Query.IncludeNames.Count == 0 || Query.IncludeNames.Any(regex => regex.IsMatch(item.Name)));

    var includedNamesAndCommits = includedNames.Where(item =>
      (Query.IncludeCommits.Count == 0 && Query.IncludeCommitRegexes.Count == 0) ||
      Query.IncludeCommits.Contains(item.Commit) ||
      Query.IncludeCommitRegexes.Any(regex => regex.IsMatch(item.Commit)));

    var includedNamesAndCommitsAndAuthors = includedNamesAndCommits.Where(item =>
      (Query.IncludeAuthors.Count == 0 && Query.IncludeAuthorRegexes.Count == 0) ||
      Query.IncludeAuthors.Contains(item.Author) ||
      Query.IncludeAuthorRegexes.Any(regex => regex.IsMatch(item.Author)));

    var includedNamesAndCommitsAndAuthorsAndMessages = includedNamesAndCommitsAndAuthors.Where(item =>
      Query.IncludeMessages.Count == 0 || Query.IncludeMessages.Any(regex => regex.IsMatch(item.Message)));

    ImmutableList<GitLogRecord> includedAndExcluded = [.. includedNamesAndCommitsAndAuthorsAndMessages.Where(item =>
      !(Query.ExcludeNames.Any(regex => regex.IsMatch(item.Name)) ||
        Query.ExcludeCommits.Contains(item.Commit) ||
        Query.ExcludeCommitRegexes.Any(regex => regex.IsMatch(item.Commit)) ||
        Query.ExcludeAuthors.Contains(item.Author) ||
        Query.ExcludeAuthorRegexes.Any(regex => regex.IsMatch(item.Author)) ||
        Query.ExcludeMessages.Any(regex => regex.IsMatch(item.Message))))];

    if (Query.Elements.Any())
    {
      return [.. includedAndExcluded.Skip(Query.Elements.First().StartPosition).Take(Query.Elements.First().Count)];
    }

    return includedAndExcluded;
  }

  public async Task<ImmutableList<GitLogRecord>> BuildAsync()
  {
    return await Task.Run(Build);
  }

  public LazyRecords<GitLogRecord> BuildLazy()
  {
    return new LazyRecords<GitLogRecord>(Build);
  }

  public IRenameBuilder Rename()
  {
    return new RenameBuilder(Query);
  }

  public IExcludeBuilder Exclude()
  {
    return new ExcludeBuilder(Query);
  }

  public IIncludeBuilder Include()
  {
    return new IncludeBuilder(Query);
  }

  public IElementsRangeBuilder Elements()
  {
    return new ElementsRangeBuilder(Query);
  }
}
