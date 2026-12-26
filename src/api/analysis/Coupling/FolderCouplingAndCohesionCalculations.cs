using Giana.Api.Core;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Giana.Api.Analysis.Coupling;

public static class FolderCouplingAndCohesionRankingCalculations
{
  public static IImmutableList<FolderCouplingAndCohesion> CreateFolderCouplingList(this IImmutableList<GitLogRecord> logRecords, IImmutableList<string> activeNames)
  {
    ArgumentNullException.ThrowIfNull(logRecords);
    ArgumentNullException.ThrowIfNull(activeNames);

    // logRecords can include historical items which are no longer active.
    var reducedNamesFromRecords = logRecords.Select(x => x.Name).ToHashSet(StringComparer.Ordinal);
    var usedNames = activeNames.Where(reducedNamesFromRecords.Contains).ToImmutableList();

    var foldersWithFiles = usedNames
      .Select(name =>
      {
        var dir = Calculations.ExtractPath(name);
        return dir.Length > 0 ? $"{dir}/" : string.Empty;
      })
      .Distinct(StringComparer.Ordinal)
      .ToList();

    var fileCouplings = FileCouplingCalculations.CreateFileCouplingList(logRecords, usedNames);

    var folderCouplingRecords = new List<FolderCouplingAndCohesion>(foldersWithFiles.Count);
    foreach (var path in foldersWithFiles)
    {
      int couplingCount = 0;
      int cohesionCount = 0;

      foreach (var rec in fileCouplings)
      {
        bool in1 = rec.Name1.StartsWith(path, StringComparison.Ordinal);
        bool in2 = rec.Name2.StartsWith(path, StringComparison.Ordinal);

        if (in1 && in2)
        {
          cohesionCount += rec.CouplingCount;
        }
        else if (in1 || in2)
        {
          couplingCount += rec.CouplingCount;
        }
      }

      double ratio = couplingCount > 0 ? cohesionCount * 1.0 / couplingCount : 1.0;

      folderCouplingRecords.Add(new FolderCouplingAndCohesion(path, couplingCount, cohesionCount, ratio));
    }

    return folderCouplingRecords.ToImmutableList();
  }
}