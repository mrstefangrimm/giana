using System;
using System.Collections.Immutable;

namespace Giana.Api.Core.Fluent;

public interface ITimeRangeBuilder : IReductionBuilder
{
  ITimeRangeBuilder In(DateTime begin, DateTime end);
  ITimeRangeBuilder And(DateTime begin, DateTime end);

  IRenameBuilder Rename();
  IIncludeBuilder Include();
  IExcludeBuilder Exclude();
  IElementsRangeBuilder Elements();
}

internal class TimeRangeBuilder : ReductionBuilder, ITimeRangeBuilder
{
  internal TimeRangeBuilder(IImmutableList<GitLogRecord> records)
  {
    Query = Reduction.CreateEmpty(records);
  }

  internal TimeRangeBuilder(LazyRecords<GitLogRecord> records)
  {
    Query = Reduction.CreateEmpty(records);
  }

  internal TimeRangeBuilder(Reduction query)
  {
    Query = query;
  }

  public ITimeRangeBuilder In(DateTime begin, DateTime end)
  {
    Query.TimePeriods.Add((begin, end));
    return this;
  }

  public ITimeRangeBuilder And(DateTime begin, DateTime end)
  {
    return In(begin, end);
  }
}
