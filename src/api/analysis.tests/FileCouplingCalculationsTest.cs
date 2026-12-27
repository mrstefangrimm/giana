using Giana.Api.Analysis.Coupling;
using System.Collections.Immutable;

namespace Giana.Api.Analysis.Tests;

public class FileCouplingCalculationsTest : CalculationsTestBase
{
  [Fact]
  public void CreateFileCouplingList_WithTestRecords_CouplingCountIsCorrect()
  {
    var result = TestRecords.CreateFileCouplingList(ActiveNames);
    Assert.Null(result.FirstOrDefault(x => x.Name1 == "Contribute.md" || x.Name2 == "Contribute.md")); // Contribute.md is not in ActiveNames.
    Assert.Null(result.FirstOrDefault(x => x.Name1 == x.Name2)); // No self-coupling.
    TestCouplingCount(result, "Readme.md", "Folder1/File1A.cs", 2);
    TestCouplingCount(result, "Readme.md", "Folder2/Folder21/File21A.cs", 1);
    TestCouplingCount(result, "Readme.md", "Properties/launchSettings.json", 1);
    TestCouplingCount(result, "Folder1/Folder1.csproj", "Folder1/File1A.cs", 1);
  }

  private static void TestCouplingCount(IImmutableList<FileCoupling> result, string name1, string name2, int count)
  {
    var coupling = result.FirstOrDefault(x => x.Name1 == name1 && x.Name2 == name2);
    if (coupling == null)
    {
      coupling = result.FirstOrDefault(x => x.Name1 == name2 && x.Name2 == name1);
    }
    Assert.Equal(count, coupling.CouplingCount);
  }
}
