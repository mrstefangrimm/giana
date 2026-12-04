using System.Collections.Immutable;

namespace Giana.Api.Core.Fluent;

public interface IElementsRangeBuilder : IReductionBuilder
{
  IReductionBuilder In(int startPosition, int count);
}

internal class ElementsRangeBuilder : ReductionBuilder, IElementsRangeBuilder
{
  internal ElementsRangeBuilder(IImmutableList<GitLogRecord> records)
  {
    Query = Reduction.CreateEmpty(records);
  }

  internal ElementsRangeBuilder(LazyRecords<GitLogRecord> records)
  {
    Query = Reduction.CreateEmpty(records);
  }

  internal ElementsRangeBuilder(Reduction query)
  {
    Query = query;
  }

  public IReductionBuilder In(int startPosition, int count)
  {
    Query.Elements.Add((startPosition, count));
    return this;
  }
}
