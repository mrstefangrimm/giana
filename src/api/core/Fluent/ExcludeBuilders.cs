using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace Giana.Api.Core.Fluent;

public interface IExcludeBuilder : IReductionBuilder
{
  IExcludeNameBuilder Name(Regex name);
  IExcludeCommitBuilder Commit(string commit);
  IExcludeAuthorBuilder Author(string author);
  IExcludeMessageBuilder Message(Regex message);
}

public interface IExcludeNameBuilder : IReductionBuilder
{
  IExcludeNameBuilder And(Regex name);
  IExcludeCommitBuilder Commit(string commit);
  IExcludeAuthorBuilder Author(string author);
  IExcludeMessageBuilder Message(Regex message);

  IIncludeBuilder Include();
  IElementsRangeBuilder Elements();
}

public interface IExcludeCommitBuilder : IReductionBuilder
{
  IExcludeCommitBuilder And(string commit);
  IExcludeNameBuilder Name(Regex name);
  IExcludeAuthorBuilder Author(string author);
  IExcludeMessageBuilder Message(Regex message);

  IIncludeBuilder Include();
  IElementsRangeBuilder Elements();
}

public interface IExcludeAuthorBuilder : IReductionBuilder
{
  IExcludeAuthorBuilder And(string author);
  IExcludeNameBuilder Name(Regex name);
  IExcludeCommitBuilder Commit(string commit);
  IExcludeMessageBuilder Message(Regex message);

  IIncludeBuilder Include();
  IElementsRangeBuilder Elements();
}

public interface IExcludeMessageBuilder : IReductionBuilder
{
  IExcludeMessageBuilder And(Regex message);
  IExcludeNameBuilder Name(Regex name);
  IExcludeCommitBuilder Commit(string commit);
  IExcludeAuthorBuilder Author(string author);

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

  public IExcludeNameBuilder Name(Regex name)
  {
    return new ExcludeNameBuilder(Query, name);
  }

  public IExcludeCommitBuilder Commit(string commit)
  {
    return new ExcludeCommitBuilder(Query, commit);
  }

  public IExcludeAuthorBuilder Author(string author)
  {
    return new ExcludeAuthorBuilder(Query, author);
  }

  public IExcludeMessageBuilder Message(Regex message)
  {
    return new ExcludeMessageBuilder(Query, message);
  }
}

internal class ExcludeNameBuilder : ReductionBuilder, IExcludeNameBuilder
{
  internal ExcludeNameBuilder(Reduction query, Regex name)
  {
    Query = query;
    Query.ExcludeNames.Add(name);
  }

  public IExcludeNameBuilder And(Regex name)
  {
    Query.ExcludeNames.Add(name);
    return this;
  }

  public IExcludeNameBuilder Name(Regex name) => new ExcludeNameBuilder(Query, name);
  public IExcludeCommitBuilder Commit(string commit) => new ExcludeCommitBuilder(Query, commit);
  public IExcludeAuthorBuilder Author(string author) => new ExcludeAuthorBuilder(Query, author);
  public IExcludeMessageBuilder Message(Regex message) => new ExcludeMessageBuilder(Query, message);
}

internal class ExcludeCommitBuilder : ReductionBuilder, IExcludeCommitBuilder
{
  internal ExcludeCommitBuilder(Reduction query, string commit)
  {
    Query = query;
    Query.ExcludeCommits.Add(commit);
  }

  public IExcludeCommitBuilder And(string commit)
  {
    Query.ExcludeCommits.Add(commit);
    return this;
  }

  public IExcludeNameBuilder Name(Regex name)
  {
    return new ExcludeNameBuilder(Query, name);
  }

  public IExcludeAuthorBuilder Author(string author)
  {
    return new ExcludeAuthorBuilder(Query, author);
  }

  public IExcludeMessageBuilder Message(Regex message)
  {
    return new ExcludeMessageBuilder(Query, message);
  }
}

internal class ExcludeAuthorBuilder : ReductionBuilder, IExcludeAuthorBuilder
{
  internal ExcludeAuthorBuilder(Reduction query, string author)
  {
    Query = query;
    Query.ExcludeAuthors.Add(author);
  }

  public IExcludeAuthorBuilder And(string author)
  {
    Query.ExcludeAuthors.Add(author);
    return this;
  }

  public IExcludeNameBuilder Name(Regex name)
  {
    return new ExcludeNameBuilder(Query, name);
  }

  public IExcludeCommitBuilder Commit(string commit)
  {
    return new ExcludeCommitBuilder(Query, commit);
  }

  public IExcludeMessageBuilder Message(Regex message)
  {
    return new ExcludeMessageBuilder(Query, message);
  }
}

internal class ExcludeMessageBuilder : ReductionBuilder, IExcludeMessageBuilder
{
  internal ExcludeMessageBuilder(Reduction query, Regex message)
  {
    Query = query;
    Query.ExcludeMessages.Add(message);
  }

  public IExcludeMessageBuilder And(Regex message)
  {
    Query.ExcludeMessages.Add(message);
    return this;
  }

  public IExcludeNameBuilder Name(Regex name) => new ExcludeNameBuilder(Query, name);
  public IExcludeCommitBuilder Commit(string commit) => new ExcludeCommitBuilder(Query, commit);
  public IExcludeAuthorBuilder Author(string author) => new ExcludeAuthorBuilder(Query, author);
}
