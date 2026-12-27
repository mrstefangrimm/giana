using Giana.Api.Core;
using System.Collections.Immutable;

namespace Giana.Api.Analysis;

public record ExecutionContext(
  IImmutableList<GitLogRecord> LogRecords,
  IImmutableList<string> ActiveNames,
  string OutputFormat,
  TextWriter Output,
  CancellationToken Cancellation);
