using Giana.Api.Analysis.Coupling;
using Giana.Api.Core;
using System.Collections.Immutable;

namespace Giana.Api.Analysis.Tests;

public class FolderCouplingCalculationsTest : CalculationsTestBase
{
  [Fact]
  public void CreateFolderCouplingList_WithTestRecords_CouplingCountIsCorrect()
  {
    var result = TestRecords.CreateFolderCouplingList(ActiveNames);
    Assert.Equal(5, result.Count()); // 5 folders: root, Folder1, Folder2, Folder2/Folder21, Properties.

    var root = result.First(x => x.FolderName == string.Empty);

    Assert.Equal(17, root.CohesionCount);
    Assert.Equal(0, root.CouplingCount); // root folder has 100% cohesion/0 coupling to other folders.
    Assert.Equal(1, root.Ratio);

    var properties = result.First(x => x.FolderName == "Properties/");
    Assert.Equal(0, properties.CohesionCount); // Properties has only one file, the cohesion is 0.
    Assert.Equal(1, properties.CouplingCount); // launchSettings.json was changed together with other files.
    Assert.Equal(0, properties.Ratio);

    var folder1 = result.First(x => x.FolderName == "Folder1/");
    Assert.Equal(1, folder1.CohesionCount); // Folder1/Folder1.csproj and Folder1/File1A.cs were committed together; the cohesion is 1.
    Assert.Equal(9, folder1.CouplingCount);

    var folder2 = result.First(x => x.FolderName == "Folder2/");
    Assert.Equal(3, folder2.CohesionCount);
    Assert.Equal(9, folder2.CouplingCount);

    var folder21 = result.First(x => x.FolderName == "Folder2/Folder21/");
    Assert.Equal(1, folder21.CohesionCount); // Folder2/Folder21/File21A.cs and Folder2/Folder21/File21B.cs were changed together; the cohesion is 1.
    Assert.Equal(8, folder21.CouplingCount);
  }

  [Fact]
  public void CreateFolderCouplingList_WithPrefixCollision_ResolvesExactFolders()
  {
    var now = DateTime.Parse("2025-01-01T10:00:00Z", Fmt);
    var records = ImmutableList.Create(
      new GitLogRecord("Repo", "foo", "0001", "Joe", "c1", now),
      new GitLogRecord("Repo", "foo_bar/baz.cs", "0001", "Joe", "c1", now));

    var active = ImmutableList.Create("foo", "foo_bar/baz.cs");

    var result = records.CreateFolderCouplingList(active);

    Assert.Equal(2, result.Count);
    Assert.Contains(result, x => x.FolderName == string.Empty && x.CohesionCount == 1 && x.CouplingCount == 0);
    Assert.Contains(result, x => x.FolderName == "foo_bar/" && x.CohesionCount == 0 && x.CouplingCount == 1);
  }

  [Fact]
  public void CreateFolderCouplingList_WithSiblingSubtreesCollision_ResolvesExactFolders()
  {
    var now = DateTime.Parse("2025-01-01T10:00:00Z", Fmt);
    var records = ImmutableList.Create(
      new GitLogRecord("Repo", "src/Common/A.cs", "0001", "Joe", "c1", now),
      new GitLogRecord("Repo", "tests/Common/B.cs", "0001", "Joe", "c1", now));

    var active = ImmutableList.Create("src/Common/A.cs", "tests/Common/B.cs");

    var result = records.CreateFolderCouplingList(active);

    Assert.Equal(2, result.Count);
    Assert.Contains(result, x => x.FolderName == "src/Common/" && x.CohesionCount == 0 && x.CouplingCount == 1);
    Assert.Contains(result, x => x.FolderName == "tests/Common/" && x.CohesionCount == 0 && x.CouplingCount == 1);
  }
}
