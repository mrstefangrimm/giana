using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace Giana.Api.Core.Fluent;

public interface IIncludeBuilder : IReductionBuilder
{
  IIncludeNameBuilder Name(string name);
  IIncludeNameBuilder Name(Regex name);
  IIncludeCommitBuilder Commit(string commit);
  IIncludeCommitBuilder Commit(Regex commit);
  IIncludeAuthorBuilder Author(string author);
  IIncludeAuthorBuilder Author(Regex author);
  IIncludeMessageBuilder Message(string message);
  IIncludeMessageBuilder Message(Regex message);
}

public interface IIncludeNameBuilder : IReductionBuilder
{
  IIncludeNameBuilder And(string name);
  IIncludeNameBuilder And(Regex name);
  IIncludeCommitBuilder Commit(string commit);
  IIncludeCommitBuilder Commit(Regex commit);
  IIncludeAuthorBuilder Author(string author);
  IIncludeAuthorBuilder Author(Regex author);
  IIncludeMessageBuilder Message(string message);
  IIncludeMessageBuilder Message(Regex message);

  IExcludeBuilder Exclude();
  IElementsRangeBuilder Elements();
}

public interface IIncludeCommitBuilder : IReductionBuilder
{
  IIncludeCommitBuilder And(string commit);
  IIncludeCommitBuilder And(Regex commit);
  IIncludeNameBuilder Name(string name);
  IIncludeNameBuilder Name(Regex name);
  IIncludeAuthorBuilder Author(string author);
  IIncludeAuthorBuilder Author(Regex author);
  IIncludeMessageBuilder Message(string message);
  IIncludeMessageBuilder Message(Regex message);

  IExcludeBuilder Exclude();
  IElementsRangeBuilder Elements();
}

public interface IIncludeAuthorBuilder : IReductionBuilder
{
  IIncludeAuthorBuilder And(string author);
  IIncludeAuthorBuilder And(Regex author);
  IIncludeNameBuilder Name(string name);
  IIncludeNameBuilder Name(Regex name);
  IIncludeCommitBuilder Commit(string commit);
  IIncludeCommitBuilder Commit(Regex commit);
  IIncludeMessageBuilder Message(string message);
  IIncludeMessageBuilder Message(Regex message);

  IExcludeBuilder Exclude();
  IElementsRangeBuilder Elements();
}

public interface IIncludeMessageBuilder : IReductionBuilder
{
  IIncludeMessageBuilder And(string message);
  IIncludeMessageBuilder And(Regex message);
  IIncludeNameBuilder Name(string name);
  IIncludeNameBuilder Name(Regex name);
  IIncludeCommitBuilder Commit(string commit);
  IIncludeCommitBuilder Commit(Regex commit);
  IIncludeAuthorBuilder Author(string author);
  IIncludeAuthorBuilder Author(Regex author);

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

  public IIncludeNameBuilder Name(string name) => Name(new Regex(name));
  public IIncludeNameBuilder Name(Regex name) => new IncludeNameBuilder(Query, name);
  public IIncludeCommitBuilder Commit(string commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeCommitBuilder Commit(Regex commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeAuthorBuilder Author(string author) => new IncludeAuthorBuilder(Query, author);
  public IIncludeAuthorBuilder Author(Regex author) => new IncludeAuthorBuilder(Query, author);
  public IIncludeMessageBuilder Message(string message) => Message(new Regex(message));
  public IIncludeMessageBuilder Message(Regex message) => new IncludeMessageBuilder(Query, message);
}

internal class IncludeNameBuilder : ReductionBuilder, IIncludeNameBuilder
{
  internal IncludeNameBuilder(Reduction query, Regex name)
  {
    Query = query;
    Query.IncludeNames.Add(name);
  }

  public IIncludeNameBuilder And(string name) => And(new Regex(name));

  public IIncludeNameBuilder And(Regex name)
  {
    Query.IncludeNames.Add(name);
    return this;
  }

  public IIncludeCommitBuilder Commit(string commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeCommitBuilder Commit(Regex commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeAuthorBuilder Author(string author) => new IncludeAuthorBuilder(Query, author);
  public IIncludeAuthorBuilder Author(Regex author) => new IncludeAuthorBuilder(Query, author);
  public IIncludeMessageBuilder Message(string message) => Message(new Regex(message));
  public IIncludeMessageBuilder Message(Regex message) => new IncludeMessageBuilder(Query, message);
}

internal class IncludeCommitBuilder : ReductionBuilder, IIncludeCommitBuilder
{
  internal IncludeCommitBuilder(Reduction query, string commit)
  {
    Query = query;
    Query.IncludeCommits.Add(commit);
  }

  internal IncludeCommitBuilder(Reduction query, Regex commit)
  {
    Query = query;
    Query.IncludeCommitRegexes.Add(commit);
  }

  public IIncludeCommitBuilder And(string commit)
  {
    Query.IncludeCommits.Add(commit);
    return this;
  }

  public IIncludeCommitBuilder And(Regex commit)
  {
    Query.IncludeCommitRegexes.Add(commit);
    return this;
  }

  public IIncludeNameBuilder Name(string name) => Name(new Regex(name));
  public IIncludeNameBuilder Name(Regex name) => new IncludeNameBuilder(Query, name);
  public IIncludeAuthorBuilder Author(string author) => new IncludeAuthorBuilder(Query, author);
  public IIncludeAuthorBuilder Author(Regex author) => new IncludeAuthorBuilder(Query, author);
  public IIncludeMessageBuilder Message(string message) => Message(new Regex(message));
  public IIncludeMessageBuilder Message(Regex message) => new IncludeMessageBuilder(Query, message);
}

internal class IncludeAuthorBuilder : ReductionBuilder, IIncludeAuthorBuilder
{
  internal IncludeAuthorBuilder(Reduction query, string author)
  {
    Query = query;
    Query.IncludeAuthors.Add(author);
  }

  internal IncludeAuthorBuilder(Reduction query, Regex author)
  {
    Query = query;
    Query.IncludeAuthorRegexes.Add(author);
  }

  public IIncludeAuthorBuilder And(string author)
  {
    Query.IncludeAuthors.Add(author);
    return this;
  }

  public IIncludeAuthorBuilder And(Regex author)
  {
    Query.IncludeAuthorRegexes.Add(author);
    return this;
  }

  public IIncludeNameBuilder Name(string name) => Name(new Regex(name));
  public IIncludeNameBuilder Name(Regex name) => new IncludeNameBuilder(Query, name);
  public IIncludeCommitBuilder Commit(string commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeCommitBuilder Commit(Regex commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeMessageBuilder Message(string message) => Message(new Regex(message));
  public IIncludeMessageBuilder Message(Regex message) => new IncludeMessageBuilder(Query, message);
}

internal class IncludeMessageBuilder : ReductionBuilder, IIncludeMessageBuilder
{
  internal IncludeMessageBuilder(Reduction query, Regex message)
  {
    Query = query;
    Query.IncludeMessages.Add(message);
  }

  public IIncludeMessageBuilder And(string message) => And(new Regex(message));

  public IIncludeMessageBuilder And(Regex message)
  {
    Query.IncludeMessages.Add(message);
    return this;
  }

  public IIncludeNameBuilder Name(string name) => Name(new Regex(name));
  public IIncludeNameBuilder Name(Regex name) => new IncludeNameBuilder(Query, name);
  public IIncludeCommitBuilder Commit(string commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeCommitBuilder Commit(Regex commit) => new IncludeCommitBuilder(Query, commit);
  public IIncludeAuthorBuilder Author(string author) => new IncludeAuthorBuilder(Query, author);
  public IIncludeAuthorBuilder Author(Regex author) => new IncludeAuthorBuilder(Query, author);
}
