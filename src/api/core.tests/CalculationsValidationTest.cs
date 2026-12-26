using FluentAssertions;
using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace Giana.Api.Core.Tests;

public class CalculationsValidationTest : CalculationsTestBase
{
  [Fact]
  public void IncludeAndExcludeAuthor_NullArguments_ThrowsArgumentNullException()
  {
    IImmutableList<GitLogRecord> nullRecords = null!;
    string nullString = null!;
    Regex nullRegex = null!;

    ((Action)(() => nullRecords.IncludeAuthor("Joe"))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.IncludeAuthor(nullString))).Should().Throw<ArgumentNullException>().WithParameterName("author");
    ((Action)(() => nullRecords.IncludeAuthor(new Regex("Joe")))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.IncludeAuthor(nullRegex))).Should().Throw<ArgumentNullException>().WithParameterName("author");

    ((Action)(() => nullRecords.ExcludeAuthor("Joe"))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.ExcludeAuthor(nullString))).Should().Throw<ArgumentNullException>().WithParameterName("author");
    ((Action)(() => nullRecords.ExcludeAuthor(new Regex("Joe")))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.ExcludeAuthor(nullRegex))).Should().Throw<ArgumentNullException>().WithParameterName("author");
  }

  [Fact]
  public void RenameAuthor_NullArguments_ThrowsArgumentNullException()
  {
    IImmutableList<GitLogRecord> nullRecords = null!;

    ((Action)(() => nullRecords.RenameAuthor("To", "From"))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.RenameAuthor(null!, "From"))).Should().Throw<ArgumentNullException>().WithParameterName("toAuthor");
    ((Action)(() => TestRecords.RenameAuthor("To", null!))).Should().Throw<ArgumentNullException>().WithParameterName("fromAuthor");
  }

  [Fact]
  public void IncludeAndExcludeName_NullArguments_ThrowsArgumentNullException()
  {
    IImmutableList<GitLogRecord> nullRecords = null!;
    string nullString = null!;
    Regex nullRegex = null!;

    ((Action)(() => nullRecords.IncludeName(".*"))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.IncludeName(nullString))).Should().Throw<ArgumentNullException>().WithParameterName("name");
    ((Action)(() => nullRecords.IncludeName(new Regex(".*")))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.IncludeName(nullRegex))).Should().Throw<ArgumentNullException>().WithParameterName("name");

    ((Action)(() => nullRecords.ExcludeName(".*"))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.ExcludeName(nullString))).Should().Throw<ArgumentNullException>().WithParameterName("name");
    ((Action)(() => nullRecords.ExcludeName(new Regex(".*")))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.ExcludeName(nullRegex))).Should().Throw<ArgumentNullException>().WithParameterName("name");
  }

  [Fact]
  public void IncludeAndExcludeMessage_NullArguments_ThrowsArgumentNullException()
  {
    IImmutableList<GitLogRecord> nullRecords = null!;
    string nullString = null!;
    Regex nullRegex = null!;

    ((Action)(() => nullRecords.IncludeMessage(".*"))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.IncludeMessage(nullString))).Should().Throw<ArgumentNullException>().WithParameterName("message");
    ((Action)(() => nullRecords.IncludeMessage(new Regex(".*")))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.IncludeMessage(nullRegex))).Should().Throw<ArgumentNullException>().WithParameterName("message");

    ((Action)(() => nullRecords.ExcludeMessage(".*"))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.ExcludeMessage(nullString))).Should().Throw<ArgumentNullException>().WithParameterName("message");
    ((Action)(() => nullRecords.ExcludeMessage(new Regex(".*")))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.ExcludeMessage(nullRegex))).Should().Throw<ArgumentNullException>().WithParameterName("message");
  }

  [Fact]
  public void IncludeAndExcludeCommit_NullArguments_ThrowsArgumentNullException()
  {
    IImmutableList<GitLogRecord> nullRecords = null!;
    string nullString = null!;
    Regex nullRegex = null!;

    ((Action)(() => nullRecords.IncludeCommit("0001"))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.IncludeCommit(nullString))).Should().Throw<ArgumentNullException>().WithParameterName("commit");
    ((Action)(() => nullRecords.IncludeCommit(new Regex("0001")))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.IncludeCommit(nullRegex))).Should().Throw<ArgumentNullException>().WithParameterName("commit");

    ((Action)(() => nullRecords.ExcludeCommit("0001"))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.ExcludeCommit(nullString))).Should().Throw<ArgumentNullException>().WithParameterName("commit");
    ((Action)(() => nullRecords.ExcludeCommit(new Regex("0001")))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.ExcludeCommit(nullRegex))).Should().Throw<ArgumentNullException>().WithParameterName("commit");
  }

  [Fact]
  public void WithTimeRange_InvalidArguments_ThrowsExpectedException()
  {
    IImmutableList<GitLogRecord> nullRecords = null!;

    ((Action)(() => nullRecords.WithTimeRange(DateTime.MinValue, DateTime.MaxValue))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.WithTimeRange(DateTime.MaxValue, DateTime.MinValue))).Should().Throw<ArgumentOutOfRangeException>().WithParameterName("begin");
  }

  [Fact]
  public void WithElements_InvalidArguments_ThrowsExpectedException()
  {
    IImmutableList<GitLogRecord> nullRecords = null!;

    ((Action)(() => nullRecords.WithElements(0, 1))).Should().Throw<ArgumentNullException>().WithParameterName("records");
    ((Action)(() => TestRecords.WithElements(-1, 1))).Should().Throw<ArgumentOutOfRangeException>().WithParameterName("startPosition");
    ((Action)(() => TestRecords.WithElements(0, -1))).Should().Throw<ArgumentOutOfRangeException>().WithParameterName("count");
  }
}
