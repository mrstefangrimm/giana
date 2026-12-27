using FluentAssertions;
using System.Text.RegularExpressions;

namespace Giana.Api.Core.Tests;

public class CalculationsIncludeExcludeTest : CalculationsTestBase
{
  [Fact]
  public void IncludeAuthor_KnownAuthor_ReturnsAuthorsRecords()
    => TestRecords.IncludeAuthor("Joe").Should().OnlyContain(item => item.Author == "Joe");

  [Fact]
  public void IncludeAuthor_UnknownAuthor_ReturnsEmptyList()
    => TestRecords.IncludeAuthor("Jim").Should().BeEmpty();

  [Fact]
  public void ExcludeAuthor_KnownAuthor_ReturnsAllButAuthorsRecords()
    => TestRecords.ExcludeAuthor("Anna")
    .Should().NotContain(item => item.Author == "Anna")
    .And.Contain(item => item.Author == "Joe");

  [Fact]
  public void ExcludeAuthor_UnknownAuthor_ReturnsAllRecords()
    => TestRecords.ExcludeAuthor("Jim").Should().HaveCount(TestRecords.Count);

  [Fact]
  public void RenameAuthor_KnownAuthors_ChangesAuthorsRecords()
    => TestRecords.RenameAuthor("Anna", "Joe").Should().NotContain(item => item.Author == "Joe").And.OnlyContain(item => item.Author == "Anna");

  [Fact]
  public void RenameAuthor_UnknownNewAuthor_RenamesCurrentAuthorsRecords()
    => TestRecords.RenameAuthor("Jim", "Joe").Should().NotContain(item => item.Author == "Joe").And.Contain(item => item.Author == "Jim").And.Contain(item => item.Author == "Anna");

  [Fact]
  public void RenameAuthor_UnknownAuthor_ReturnsCurrentAuthorsRecords()
    => TestRecords.RenameAuthor("Anna", "Jim").Should().Contain(item => item.Author == "Anna").And.Contain(item => item.Author == "Joe");

  [Fact]
  public void IncludeName_KnownName_ReturnsNamesRecords()
    => TestRecords.IncludeName(new Regex(".*File.*A.cs")).Should().Contain(item => item.Name == "File0A.cs" || item.Name == "Folder1/File1A.cs" || item.Name == "Folder2/Folder21/File21A.cs");

  [Fact]
  public void IncludeName_UnknownName_ReturnsEmptyList()
    => TestRecords.IncludeName(new Regex(".*Dir.*")).Should().BeEmpty();

  [Fact]
  public void ExcludeName_KnownName_ReturnsAllButRecordsWithName()
    => TestRecords.ExcludeName(new Regex("Folder.*")).Should().Contain(item => item.Name.StartsWith("File"));

  [Fact]
  public void ExcludeName_UnknownName_ReturnsAllRecords()
    => TestRecords.ExcludeName(new Regex(".*Dir.*")).Should().HaveCount(TestRecords.Count);

  [Fact]
  public void IncludeName_KnownMessage_ReturnsAuthorsRecords()
  => TestRecords.IncludeMessage(new Regex("^(First|Third).*"))
    .Should().Contain(item => item.Commit == "0001" || item.Commit == "0003")
    .And.NotContain(item => item.Commit == "0002");

  [Fact]
  public void IncludeName_UnknownMessage_ReturnsEmptyList()
    => TestRecords.IncludeMessage(new Regex("^Forth.*")).Should().BeEmpty();

  [Fact]
  public void ExcludeName_KnownMessage_ReturnsAllButRecordsWithMessage()
    => TestRecords.ExcludeMessage(new Regex("^(Second|Third).*"))
    .Should().Contain(item => item.Commit == "0001")
    .And.NotContain(item => item.Commit == "0002" || item.Commit == "0003");

  [Fact]
  public void ExcludeName_UnknownMessage_ReturnsAllRecords()
    => TestRecords.ExcludeMessage(new Regex("^Forth.*")).Should().HaveCount(TestRecords.Count);

  [Fact]
  public void IncludeCommit_KnownCommit_ReturnsCommitsRecords()
    => TestRecords.IncludeCommit("0002").Should().OnlyContain(item => item.Commit == "0002");

  [Fact]
  public void IncludeCommit_UnknownCommit_ReturnsEmptyList()
    => TestRecords.IncludeCommit("xyz").Should().BeEmpty();

  [Fact]
  public void ExcludeCommit_KnownCommit_ReturnsAllButCommitsRecords()
    => TestRecords.ExcludeCommit("0001")
    .Should().NotContain(item => item.Commit == "0001")
    .And.Contain(item => item.Commit == "0002" || item.Commit == "0003");

  [Fact]
  public void ExcludeCommit_UnknownCommit_ReturnsAllRecords()
    => TestRecords.ExcludeCommit("xyz").Should().HaveCount(TestRecords.Count);

  [Fact]
  public void ExcludeAuthor_DuplicateRecords_PreservesDuplicates()
  {
    var duplicated = TestRecords.AddRange(TestRecords);
    duplicated.ExcludeAuthor("unknown").Should().HaveCount(duplicated.Count);
  }
}