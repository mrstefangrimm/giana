using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace Giana.Api.Core.Fluent;

public interface IExcludeBuilder : IReductionBuilder
{
  IExcludeNameBuilder Name(string name);
  IExcludeNameBuilder Name(Regex name);
  IExcludeCommitBuilder Commit(string commit);
  IExcludeCommitBuilder Commit(Regex commit);
  IExcludeAuthorBuilder Author(string author);
  IExcludeAuthorBuilder Author(Regex author);
  IExcludeMessageBuilder Message(string message);
  IExcludeMessageBuilder Message(Regex message);
}

public interface IExcludeNameBuilder : IReductionBuilder
{
  IExcludeNameBuilder And(string name);
  IExcludeNameBuilder And(Regex name);
  IExcludeCommitBuilder Commit(string commit);
  IExcludeCommitBuilder Commit(Regex commit);
  IExcludeAuthorBuilder Author(string author);
  IExcludeAuthorBuilder Author(Regex author);
  IExcludeMessageBuilder Message(string message);
  IExcludeMessageBuilder Message(Regex message);

  IIncludeBuilder Include();
  IElementsRangeBuilder Elements();
}

public interface IExcludeCommitBuilder : IReductionBuilder
{
  IExcludeCommitBuilder And(string commit);
  IExcludeCommitBuilder And(Regex commit);
  IExcludeNameBuilder Name(string name);
  IExcludeNameBuilder Name(Regex name);
  IExcludeAuthorBuilder Author(string author);
  IExcludeAuthorBuilder Author(Regex author);
  IExcludeMessageBuilder Message(string message);
  IExcludeMessageBuilder Message(Regex message);

  IIncludeBuilder Include();
  IElementsRangeBuilder Elements();
}

public interface IExcludeAuthorBuilder : IReductionBuilder
{
  IExcludeAuthorBuilder And(string author);
  IExcludeAuthorBuilder And(Regex author);
  IExcludeNameBuilder Name(string name);
  IExcludeNameBuilder Name(Regex name);
  IExcludeCommitBuilder Commit(string commit);
  IExcludeCommitBuilder Commit(Regex commit);
  IExcludeMessageBuilder Message(string message);
  IExcludeMessageBuilder Message(Regex message);

  IIncludeBuilder Include();
  IElementsRangeBuilder Elements();
}

public interface IExcludeMessageBuilder : IReductionBuilder
{
  IExcludeMessageBuilder And(string message);
  IExcludeMessageBuilder And(Regex message);
  IExcludeNameBuilder Name(string name);
  IExcludeNameBuilder Name(Regex name);
  IExcludeCommitBuilder Commit(string commit);
  IExcludeCommitBuilder Commit(Regex commit);
  IExcludeAuthorBuilder Author(string author);
  IExcludeAuthorBuilder Author(Regex author);

  IIncludeBuilder Include();
  IElementsRangeBuilder Elements();
}

internal class ExcludeBuilder : ReductionBuilder, IExcludeBuilder
{
  internal ExcludeBuilder(IImmutableList<GitLogRecord> records)
  {
    Query = Reduction.CreateEmpty(records);
  }

  internal ExcludeBuilder(LazyRecords<GitLogRecord> records)
  {
    Query = Reduction.CreateEmpty(records);
  }

  internal ExcludeBuilder(Reduction query)
  {
    Query = query;
  }

  public IExcludeNameBuilder Name(string name) => Name(new Regex(name));
  public IExcludeNameBuilder Name(Regex name) => new ExcludeNameBuilder(Query, name);
  public IExcludeCommitBuilder Commit(string commit) => new ExcludeCommitBuilder(Query, commit);
  public IExcludeCommitBuilder Commit(Regex commit) => new ExcludeCommitBuilder(Query, commit);
  public IExcludeAuthorBuilder Author(string author) => new ExcludeAuthorBuilder(Query, author);
  public IExcludeAuthorBuilder Author(Regex author) => new ExcludeAuthorBuilder(Query, author);
  public IExcludeMessageBuilder Message(string message) => Message(new Regex(message));
  public IExcludeMessageBuilder Message(Regex message) => new ExcludeMessageBuilder(Query, message);
}

internal class ExcludeNameBuilder : ReductionBuilder, IExcludeNameBuilder
{
  internal ExcludeNameBuilder(Reduction query, Regex name)
  {
    Query = query;
    Query.ExcludeNames.Add(name);
  }

  public IExcludeNameBuilder And(string name) => And(new Regex(name));

  public IExcludeNameBuilder And(Regex name)
  {
    Query.ExcludeNames.Add(name);
    return this;
  }

  public IExcludeNameBuilder Name(string name) => Name(new Regex(name));
  public IExcludeNameBuilder Name(Regex name) => new ExcludeNameBuilder(Query, name);
  public IExcludeCommitBuilder Commit(string commit) => new ExcludeCommitBuilder(Query, commit);
  public IExcludeCommitBuilder Commit(Regex commit) => new ExcludeCommitBuilder(Query, commit);
  public IExcludeAuthorBuilder Author(string author) => new ExcludeAuthorBuilder(Query, author);
  public IExcludeAuthorBuilder Author(Regex author) => new ExcludeAuthorBuilder(Query, author);
  public IExcludeMessageBuilder Message(string message) => Message(new Regex(message));
  public IExcludeMessageBuilder Message(Regex message) => new ExcludeMessageBuilder(Query, message);
}

internal class ExcludeCommitBuilder : ReductionBuilder, IExcludeCommitBuilder
{
  internal ExcludeCommitBuilder(Reduction query, string commit)
  {
    Query = query;
    Query.ExcludeCommits.Add(commit);
  }

  internal ExcludeCommitBuilder(Reduction query, Regex commit)
  {
    Query = query;
    Query.ExcludeCommitRegexes.Add(commit);
  }

  public IExcludeCommitBuilder And(string commit)
  {
    Query.ExcludeCommits.Add(commit);
    return this;
  }

  public IExcludeCommitBuilder And(Regex commit)
  {
    Query.ExcludeCommitRegexes.Add(commit);
    return this;
  }

  public IExcludeNameBuilder Name(string name) => Name(new Regex(name));
  public IExcludeNameBuilder Name(Regex name) => new ExcludeNameBuilder(Query, name);
  public IExcludeAuthorBuilder Author(string author) => new ExcludeAuthorBuilder(Query, author);
  public IExcludeAuthorBuilder Author(Regex author) => new ExcludeAuthorBuilder(Query, author);
  public IExcludeMessageBuilder Message(string message) => Message(new Regex(message));
  public IExcludeMessageBuilder Message(Regex message) => new ExcludeMessageBuilder(Query, message);
}

internal class ExcludeAuthorBuilder : ReductionBuilder, IExcludeAuthorBuilder
{
  internal ExcludeAuthorBuilder(Reduction query, string author)
  {
    Query = query;
    Query.ExcludeAuthors.Add(author);
  }

  internal ExcludeAuthorBuilder(Reduction query, Regex author)
  {
    Query = query;
    Query.ExcludeAuthorRegexes.Add(author);
  }

  public IExcludeAuthorBuilder And(string author)
  {
    Query.ExcludeAuthors.Add(author);
    return this;
  }

  public IExcludeAuthorBuilder And(Regex author)
  {
    Query.ExcludeAuthorRegexes.Add(author);
    return this;
  }

  public IExcludeNameBuilder Name(string name) => Name(new Regex(name));
  public IExcludeNameBuilder Name(Regex name) => new ExcludeNameBuilder(Query, name);
  public IExcludeCommitBuilder Commit(string commit) => new ExcludeCommitBuilder(Query, commit);
  public IExcludeCommitBuilder Commit(Regex commit) => new ExcludeCommitBuilder(Query, commit);
  public IExcludeMessageBuilder Message(string message) => Message(new Regex(message));
  public IExcludeMessageBuilder Message(Regex message) => new ExcludeMessageBuilder(Query, message);
}

internal class ExcludeMessageBuilder : ReductionBuilder, IExcludeMessageBuilder
{
  internal ExcludeMessageBuilder(Reduction query, Regex message)
  {
    Query = query;
    Query.ExcludeMessages.Add(message);
  }

  public IExcludeMessageBuilder And(string message) => And(new Regex(message));

  public IExcludeMessageBuilder And(Regex message)
  {
    Query.ExcludeMessages.Add(message);
    return this;
  }

  public IExcludeNameBuilder Name(string name) => Name(new Regex(name));
  public IExcludeNameBuilder Name(Regex name) => new ExcludeNameBuilder(Query, name);
  public IExcludeCommitBuilder Commit(string commit) => new ExcludeCommitBuilder(Query, commit);
  public IExcludeCommitBuilder Commit(Regex commit) => new ExcludeCommitBuilder(Query, commit);
  public IExcludeAuthorBuilder Author(string author) => new ExcludeAuthorBuilder(Query, author);
  public IExcludeAuthorBuilder Author(Regex author) => new ExcludeAuthorBuilder(Query, author);
}
