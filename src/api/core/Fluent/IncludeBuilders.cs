using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace Giana.Api.Core.Fluent;

public interface IIncludeBuilder : IReductionBuilder
{
  IIncludeNameBuilder Name(Regex name);
  IIncludeCommitBuilder Commit(string commit);
  IIncludeAuthorBuilder Author(string author);
  IIncludeMessageBuilder Message(Regex message);
}

public interface IIncludeNameBuilder : IReductionBuilder
{
  IIncludeNameBuilder And(Regex name);
  IIncludeCommitBuilder Commit(string commit);
  IIncludeAuthorBuilder Author(string author);
  IIncludeMessageBuilder Message(Regex message);

  IExcludeBuilder Exclude();
  IElementsRangeBuilder Elements();
}

public interface IIncludeCommitBuilder : IReductionBuilder
{
  IIncludeCommitBuilder And(string commit);
  IIncludeNameBuilder Name(Regex name);
  IIncludeAuthorBuilder Author(string author);
  IIncludeMessageBuilder Message(Regex message);

  IExcludeBuilder Exclude();
  IElementsRangeBuilder Elements();
}

public interface IIncludeAuthorBuilder : IReductionBuilder
{
  IIncludeAuthorBuilder And(string author);
  IIncludeNameBuilder Name(Regex name);
  IIncludeCommitBuilder Commit(string commit);
  IIncludeMessageBuilder Message(Regex message);

  IExcludeBuilder Exclude();
  IElementsRangeBuilder Elements();
}

public interface IIncludeMessageBuilder : IReductionBuilder
{
  IIncludeMessageBuilder And(Regex message);
  IIncludeNameBuilder Name(Regex name);
  IIncludeCommitBuilder Commit(string commit);
  IIncludeAuthorBuilder Author(string author);

  IExcludeBuilder Exclude();
  IElementsRangeBuilder Elements();
}

internal class IncludeBuilder : ReductionBuilder, IIncludeBuilder
{
  internal IncludeBuilder(IImmutableList<GitLogRecord> records)
  {
    Query = Reduction.CreateEmpty(records);
  }

  internal IncludeBuilder(LazyRecords<GitLogRecord> records)
  {
    Query = Reduction.CreateEmpty(records);
  }

  internal IncludeBuilder(Reduction query)
  {
    Query = query;
  }

  public IIncludeNameBuilder Name(Regex name) => new IncludeNameBuilder(Query, name);
  public IIncludeCommitBuilder Commit(string commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeAuthorBuilder Author(string author) => new IncludeAuthorBuilder(Query, author);
  public IIncludeMessageBuilder Message(Regex message) => new IncludeMessageBuilder(Query, message);
}

internal class IncludeNameBuilder : ReductionBuilder, IIncludeNameBuilder
{
  internal IncludeNameBuilder(Reduction query, Regex name)
  {
    Query = query;
    Query.IncludeNames.Add(name);
  }

  public IIncludeNameBuilder And(Regex name)
  {
    Query.IncludeNames.Add(name);
    return this;
  }

  public IIncludeCommitBuilder Commit(string commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeAuthorBuilder Author(string author) => new IncludeAuthorBuilder(Query, author);
  public IIncludeMessageBuilder Message(Regex message) => new IncludeMessageBuilder(Query, message);
}

internal class IncludeCommitBuilder : ReductionBuilder, IIncludeCommitBuilder
{
  internal IncludeCommitBuilder(Reduction query, string commit)
  {
    Query = query;
    Query.IncludeCommits.Add(commit);
  }

  public IIncludeCommitBuilder And(string commit)
  {
    Query.IncludeCommits.Add(commit);
    return this;
  }

  public IIncludeNameBuilder Name(Regex name) => new IncludeNameBuilder(Query, name);
  public IIncludeAuthorBuilder Author(string author) => new IncludeAuthorBuilder(Query, author);
  public IIncludeMessageBuilder Message(Regex message) => new IncludeMessageBuilder(Query, message);
}

internal class IncludeAuthorBuilder : ReductionBuilder, IIncludeAuthorBuilder
{
  internal IncludeAuthorBuilder(Reduction query, string author)
  {
    Query = query;
    Query.IncludeAuthors.Add(author);
  }

  public IIncludeAuthorBuilder And(string author)
  {
    Query.IncludeAuthors.Add(author);
    return this;
  }

  public IIncludeNameBuilder Name(Regex name) => new IncludeNameBuilder(Query, name);
  public IIncludeCommitBuilder Commit(string commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeMessageBuilder Message(Regex message) => new IncludeMessageBuilder(Query, message);
}

internal class IncludeMessageBuilder : ReductionBuilder, IIncludeMessageBuilder
{
  internal IncludeMessageBuilder(Reduction query, Regex message)
  {
    Query = query;
    Query.IncludeMessages.Add(message);
  }

  public IIncludeMessageBuilder And(Regex message)
  {
    Query.IncludeMessages.Add(message);
    return this;
  }

  public IIncludeNameBuilder Name(Regex name) => new IncludeNameBuilder(Query, name);
  public IIncludeCommitBuilder Commit(string commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeAuthorBuilder Author(string author) => new IncludeAuthorBuilder(Query, author);
}
