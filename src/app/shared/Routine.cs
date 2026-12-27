using Giana.Api.Core;
using System.Collections.Immutable;
using System.Text.RegularExpressions;
using ExecutionContext = Giana.Api.Analysis.ExecutionContext;

namespace Giana.App.Shared;

public class Routine
{
  public string OutputFormat { get; internal set; } = string.Empty;

  public ICollection<string> Sources { get; internal set; } = [];
  public DateTime? CommitsSince { get; internal set; }

  public ICollection<(Func<IImmutableList<GitLogRecord>, DateTime, DateTime, ImmutableList<GitLogRecord>> Invoke, DateTime Begin, DateTime End)> TimeRanges { get; internal set; } = [];
  public ICollection<(Func<IImmutableList<GitLogRecord>, string, string, ImmutableList<GitLogRecord>> Invoke, string To, string From)> Renames { get; internal set; } = [];
  public ICollection<(Func<IImmutableList<GitLogRecord>, Regex, ImmutableList<GitLogRecord>> Invoke, Regex Argument)> Reductions { get; internal set; } = [];

  public Action<ExecutionContext> Analyze { get; internal set; } = null!;
}
