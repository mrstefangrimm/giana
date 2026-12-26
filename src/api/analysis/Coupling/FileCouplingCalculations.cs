using Giana.Api.Core;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Giana.Api.Analysis.Coupling;

public static class FileCouplingCalculations
{
  public static IImmutableList<FileCoupling> CreateFileCouplingList(this IImmutableList<GitLogRecord> logRecords, IImmutableList<string> activeNames)
  {
    ArgumentNullException.ThrowIfNull(logRecords);
    ArgumentNullException.ThrowIfNull(activeNames);

    // logRecords can include historical items which are no longer active.
    var activeSet = new HashSet<string>(activeNames, StringComparer.Ordinal);
    var couplingCounts = new Dictionary<(string Name1, string Name2), int>();

    foreach (var change in logRecords.GroupBy(change => change.Commit))
    {
      var committedFiles = change
        .Select(x => x.Name)
        .Where(activeSet.Contains)
        .Distinct(StringComparer.Ordinal)
        .ToArray();

      for (int n = 0; n < committedFiles.Length; n++)
      {
        for (int m = n + 1; m < committedFiles.Length; m++)
        {
          var pair = string.CompareOrdinal(committedFiles[n], committedFiles[m]) < 0
            ? (committedFiles[n], committedFiles[m])
            : (committedFiles[m], committedFiles[n]);

          couplingCounts[pair] = couplingCounts.GetValueOrDefault(pair) + 1;
        }
      }
    }

    return couplingCounts
      .Select(kvp => new FileCoupling(Name1: kvp.Key.Name1, Name2: kvp.Key.Name2, CouplingCount: kvp.Value))
      .ToImmutableList();
  }
}
