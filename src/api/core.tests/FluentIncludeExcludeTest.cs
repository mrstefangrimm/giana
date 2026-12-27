using FluentAssertions;
using Giana.Api.Core.Fluent;
using System.Text.RegularExpressions;

namespace Giana.Api.Core.Tests;

public class FluentIncludeExcludeTest : FluentTestBase
{
  [Fact]
  public void IncludeName_KnownName_ReturnsNamesRecords()
  => TestRecords
  .Include()
  .Name(new Regex(".*File.*A.cs"))
  .Build()
  .Should().Contain(item => item.Name == "File0A.cs" || item.Name == "Folder1/File1A.cs" || item.Name == "Folder2/Folder21/File21A.cs");

  [Fact]
  public void IncludeName_UnknownName_ReturnsEmptyList()
    => TestRecords
    .Include()
    .Name(new Regex(".*Dir.*"))
    .Build()
    .Should().BeEmpty();

  [Fact]
  public void ExcludeName_KnownName_ReturnsAllButRecordsWithName()
    => TestRecords
    .Exclude()
    .Name(new Regex("Folder.*"))
    .Build()
    .Should().Contain(item => item.Name.StartsWith("File"));

  [Fact]
  public void ExcludeName_UnknownName_ReturnsAllRecords()
    => TestRecords
    .Exclude()
    .Name(new Regex(".*Dir.*"))
    .Build()
    .Should().HaveCount(TestRecords.Count);

  [Fact]
  public void IncludeCommit_KnownCommit_ReturnsCommitsRecords()
  => TestRecords
  .Include()
  .Commit("0002")
  .Build()
  .Should().OnlyContain(item => item.Commit == "0002");

  [Fact]
  public void IncludeCommit_UnknownCommit_ReturnsEmptyList()
    => TestRecords
    .Include()
    .Commit("xyz")
    .Build()
    .Should().BeEmpty();

  [Fact]
  public void ExcludeCommit_KnownCommit_ReturnsAllButCommitsRecords()
    => TestRecords
    .Exclude()
    .Commit("0001")
    .Build()
    .Should().NotContain(item => item.Commit == "0001")
    .And.Contain(item => item.Commit == "0002" || item.Commit == "0003");

  [Fact]
  public void ExcludeCommit_UnknownCommit_ReturnsAllRecords()
    => TestRecords
    .Exclude()
    .Commit("xyz")
    .Build()
    .Should().HaveCount(TestRecords.Count);

  [Fact]
  public void IncludeAuthor_KnownAuthor_ReturnsAuthorsRecords()
    => TestRecords
    .Include()
    .Author("Joe")
    .Build()
    .Should().OnlyContain(item => item.Author == "Joe");

  [Fact]
  public void IncludeAuthor_UnknownAuthor_ReturnsEmptyList()
    => TestRecords
    .Include()
    .Author("Jim")
    .Build()
    .Should().BeEmpty();

  [Fact]
  public void ExcludeAuthor_KnownAuthor_ReturnsAllButAuthorsRecords()
    => TestRecords
    .Exclude()
    .Author("Anna")
    .Build()
    .Should().NotContain(item => item.Author == "Anna")
    .And.Contain(item => item.Author == "Joe");

  [Fact]
  public void ExcludeAuthor_UnknownAuthor_ReturnsAllRecords()
    => TestRecords
    .Exclude()
    .Author("Jim")
    .Build()
    .Should().HaveCount(TestRecords.Count);

  [Fact]
  public void IncludeMessage_KnownMessage_ReturnsRecordsWithMessage()
  => TestRecords
    .Include()
    .Message(new Regex("^(First|Third).*"))
    .Build()
    .Should().Contain(item => item.Commit == "0001" || item.Commit == "0003")
    .And.NotContain(item => item.Commit == "0002");

  [Fact]
  public void IncludeMessage_UnknownMessage_ReturnsEmptyList()
    => TestRecords
    .Include()
    .Message(new Regex("^Forth.*"))
    .Build()
    .Should().BeEmpty();

  [Fact]
  public void ExcludeMessage_KnownMessage_ReturnsAllButRecordsWithMessage()
    => TestRecords
    .Exclude()
    .Message(new Regex("^(Second|Third).*"))
    .Build()
    .Should().Contain(item => item.Commit == "0001")
    .And.NotContain(item => item.Commit == "0002" || item.Commit == "0003");

  [Fact]
  public void ExcludeMessage_UnknownMessage_ReturnsAllRecords()
    => TestRecords
    .Exclude()
    .Message(new Regex("^Forth.*"))
    .Build()
    .Should().HaveCount(TestRecords.Count);

  [Fact]
  public void ExcludeAuthor_DuplicateRecords_PreservesDuplicates()
  {
    var duplicated = TestRecords.AddRange(TestRecords);
    duplicated
      .Exclude()
      .Author("unknown")
      .Build()
      .Should().HaveCount(duplicated.Count);
  }

  [Fact]
  public void IncludeAndExclude_StringAndRegexOverloads_WorkConsistently()
  {
    TestRecords.Include().Name(".*File.*A.cs").Build()
      .Should().Contain(item => item.Name == "Folder1/File1A.cs");

    TestRecords.Include().Message("^First.*").Build()
      .Should().OnlyContain(item => item.Commit == "0001");

    TestRecords.Include().Author(new Regex("^Jo")).Build()
      .Should().OnlyContain(item => item.Author == "Joe");

    TestRecords.Include().Commit(new Regex("^000[12]$")).Build()
      .Should().NotContain(item => item.Commit == "0003");

    TestRecords.Exclude().Author(new Regex("^An")).Build()
      .Should().NotContain(item => item.Author == "Anna");

    TestRecords.Exclude().Commit(new Regex("^0001$")).Build()
      .Should().NotContain(item => item.Commit == "0001");
  }
}