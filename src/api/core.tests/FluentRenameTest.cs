using FluentAssertions;
using Giana.Api.Core.Fluent;

namespace Giana.Api.Core.Tests;

public class FluentRenameTest : FluentTestBase
{
  [Fact]
  public void RenameAuthor_KnownAuthors_ChangesAuthorsRecords()
    => TestRecords
    .Rename()
    .Author("Anna", "Joe")
    .Build()
    .Should().NotContain(item => item.Author == "Joe").And.OnlyContain(item => item.Author == "Anna");

  [Fact]
  public void RenameAuthor_UnknownNewAuthor_RenamesCurrentAuthorsRecords()
    => TestRecords
    .Rename()
    .Author("Jim", "Joe")
    .Build()
    .Should().NotContain(item => item.Author == "Joe").And.Contain(item => item.Author == "Jim").And.Contain(item => item.Author == "Anna");

  [Fact]
  public void RenameAuthor_UnknownAuthor_ReturnsCurrentAuthorsRecords()
    => TestRecords
    .Rename()
    .Author("Anna", "Jim")
    .Build()
    .Should().Contain(item => item.Author == "Anna").And.Contain(item => item.Author == "Joe");

  [Fact]
  public void RenameAuthor_ChainedRenames_AppliesInOrder()
    => TestRecords
    .Rename()
    .Author("Bob", "Joe")
    .And("Robert", "Bob")
    .Build()
    .Should().NotContain(item => item.Author == "Joe" || item.Author == "Bob")
    .And.Contain(item => item.Author == "Robert")
    .And.Contain(item => item.Author == "Anna");
}
