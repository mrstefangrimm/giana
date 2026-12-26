using Giana.Api.Analysis.Coupling;

namespace Giana.Api.Analysis.Tests;

public class ProjectCouplingCalculationsTest : CalculationsTestBase
{
  [Fact]
  public void CreateProjectCouplingList_WithTestRecords_CouplingCountIsCorrect()
  {
    var result = TestRecords.CreateProjectCouplingList(ActiveNames);
    Assert.Equal(2, result.Count()); // 2 projects

    var folder1Csproj = result.First(x => x.ProjectName == "Folder1/Folder1.csproj");
    Assert.Equal(1, folder1Csproj.CohesionCount);
    Assert.Equal(9, folder1Csproj.CouplingCount);

    var folder2Csproj = result.First(x => x.ProjectName == "Folder2/Folder2.csproj");
    Assert.Equal(3, folder2Csproj.CohesionCount);
    Assert.Equal(9, folder2Csproj.CouplingCount);
  }
}
