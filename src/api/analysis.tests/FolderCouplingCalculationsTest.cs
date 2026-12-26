using Giana.Api.Analysis.Coupling;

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
}
