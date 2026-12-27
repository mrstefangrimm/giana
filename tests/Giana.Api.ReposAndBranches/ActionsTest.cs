using Giana.Api.Load;
using System.Diagnostics;

namespace Giana.Api.ReposAndBranches;

public class ActionsTest
{
  private static readonly string GitExePath =
    OperatingSystem.IsWindows()
      ? @"C:\Program Files\Git\bin\git.exe"
      : "/usr/bin/git";

  [Fact]
  public void RequestGitLog_WithEmptyCommits_ParsesCommitsWithoutCrashing()
  {
    string repoDir = CreateTempGitRepo();
    try
    {
      RunGit(repoDir, "commit", "--allow-empty", "-m", "Empty initial");
      File.WriteAllText(Path.Combine(repoDir, "a.txt"), "hello");
      RunGit(repoDir, "add", "a.txt");
      RunGit(repoDir, "commit", "-m", "Add a.txt");
      RunGit(repoDir, "commit", "--allow-empty", "-m", "Empty trailing");

      var records = Actions.RequestGitLog(GitExePath, "test-repo", repoDir);

      Assert.Single(records);
      Assert.Equal("a.txt", records[0].Name);
      Assert.Equal("Add a.txt", records[0].Message);
      Assert.Equal("test-repo", records[0].RepoName);
    }
    finally
    {
      DeleteDirectory(repoDir);
    }
  }

  [Fact]
  public void CreateCloneFromUri_InvalidUri_ThrowsInvalidOperationException()
  {
    string missingPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    Assert.Throws<InvalidOperationException>(() => Actions.CreateCloneFromUri(GitExePath, missingPath));
  }

  [Fact]
  public void RequestRepositoryName_WithGithubRemote_ReturnsCleanRepoName()
  {
    string repoDir = CreateTempGitRepo();
    try
    {
      RunGit(repoDir, "remote", "add", "origin", "https://github.com/mrstefangrimm/giana.git");

      Assert.Equal("giana", Actions.RequestRepositoryName(GitExePath, repoDir));
    }
    finally
    {
      DeleteDirectory(repoDir);
    }
  }

  [Fact]
  public void RequestRepositoryName_WithGitlabRemote_ReturnsCleanRepoName()
  {
    string repoDir = CreateTempGitRepo();
    try
    {
      RunGit(repoDir, "remote", "add", "origin", "https://gitlab.com/tortoisegit/tortoisegit.git");

      Assert.Equal("tortoisegit", Actions.RequestRepositoryName(GitExePath, repoDir));
    }
    finally
    {
      DeleteDirectory(repoDir);
    }
  }

  private static string CreateTempGitRepo()
  {
    string dir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
    Directory.CreateDirectory(dir);
    RunGit(dir, "init");
    RunGit(dir, "config", "user.email", "test@example.com");
    RunGit(dir, "config", "user.name", "Test User");
    return dir;
  }

  private static void RunGit(string workingDir, params string[] args)
  {
    var psi = new ProcessStartInfo
    {
      FileName = GitExePath,
      WorkingDirectory = workingDir,
      CreateNoWindow = true,
      RedirectStandardError = true,
      RedirectStandardOutput = true,
      UseShellExecute = false
    };
    foreach (var arg in args)
    {
      psi.ArgumentList.Add(arg);
    }

    using var proc = Process.Start(psi)!;
    string stderr = proc.StandardError.ReadToEnd();
    proc.WaitForExit();
    if (proc.ExitCode != 0)
    {
      throw new InvalidOperationException($"git {string.Join(' ', args)} failed: {stderr}");
    }
  }

  private static void DeleteDirectory(string dir)
  {
    if (!Directory.Exists(dir)) return;

    foreach (var file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
    {
      File.SetAttributes(file, File.GetAttributes(file) & ~FileAttributes.ReadOnly);
    }
    Directory.Delete(dir, true);
  }
}
