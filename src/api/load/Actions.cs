// Ignore Spelling: exe
// Ignore Spelling: uri

using Giana.Api.Core;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Giana.Api.Load;

public static class Actions
{
  public static ImmutableList<GitLogRecord> RequestGitLog(string gitExePath, string repositoryName, string repositoryRoot, DateTime commitsSince = default)
  {
    return GitLog(gitExePath, repositoryName, repositoryRoot, commitsSince, CancellationToken.None);
  }

  public static Task<ImmutableList<GitLogRecord>> RequestGitLogAsync(string gitExePath, string repositoryName, string repositoryRoot, DateTime commitsSince = default, CancellationToken cancellationToken = default)
  {
    return Task.Run(() => GitLog(gitExePath, repositoryName, repositoryRoot, commitsSince, cancellationToken), cancellationToken);
  }

  private static ImmutableList<GitLogRecord> GitLog(string gitExePath, string repositoryName, string repositoryRoot, DateTime commitsSince, CancellationToken cancellationToken)
  {
    ArgumentException.ThrowIfNullOrEmpty(gitExePath);
    ArgumentException.ThrowIfNullOrEmpty(repositoryName);
    ArgumentException.ThrowIfNullOrEmpty(repositoryRoot);

    using var gitProcess = CreateAndStartGitProcess(
      repositoryRoot,
      gitExePath,
      ["log", "--pretty=format:%h^%an^%as^%s", "--date-order", "--name-status"]);
    using var cancelRegistration = cancellationToken.Register(() => TerminateProcess(gitProcess));

    var stderrTask = gitProcess.StandardError.ReadToEndAsync(CancellationToken.None);
    var records = new List<GitLogRecord>();
    bool stoppedEarly = false;

    CommitHeader? currentCommit = null;
    while (gitProcess.StandardOutput.ReadLine() is { } line)
    {
      if (cancellationToken.IsCancellationRequested)
      {
        TerminateProcess(gitProcess);
        throw new OperationCanceledException(cancellationToken);
      }

      if (string.IsNullOrEmpty(line))
      {
        currentCommit = null;
        continue;
      }

      if (currentCommit is { } commit && TryParseStatusLine(line, out string changedName))
      {
        records.Add(new GitLogRecord(
          RepoName: repositoryName,
          Name: changedName,
          Commit: commit.Hash,
          Author: commit.Author,
          Message: commit.Message,
          Date: commit.Date));
        continue;
      }

      if (TryParseCommitLine(line, out var parsedCommit))
      {
        if (parsedCommit.Date < commitsSince)
        {
          stoppedEarly = true;
          break;
        }

        currentCommit = parsedCommit;
      }
    }

    if (stoppedEarly)
    {
      gitProcess.StandardOutput.Close();
      gitProcess.StandardError.Close();
      if (!gitProcess.WaitForExit(2000))
      {
        TerminateProcess(gitProcess);
        gitProcess.WaitForExit();
      }
    }
    else
    {
      gitProcess.WaitForExit();
      string err = stderrTask.GetAwaiter().GetResult();
      if (gitProcess.ExitCode != 0)
      {
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(err)
          ? $"git log exited with code {gitProcess.ExitCode}."
          : err);
      }
    }

    return [.. records];
  }


  public static ImmutableList<string> RequestActiveNames(string gitExePath, string repositoryRoot)
  {
    return ActiveNames(gitExePath, repositoryRoot, null, CancellationToken.None);
  }

  public static ImmutableList<string> RequestActiveNamesFromBranch(string gitExePath, string repositoryRoot, string? branch)
  {
    return ActiveNames(gitExePath, repositoryRoot, branch, CancellationToken.None);
  }

  public static Task<ImmutableList<string>> RequestActiveNamesAsync(string gitExePath, string repositoryRoot, CancellationToken cancellationToken = default)
  {
    return Task.Run(() => ActiveNames(gitExePath, repositoryRoot, null, cancellationToken), cancellationToken);
  }

  public static Task<ImmutableList<string>> RequestActiveNamesFromBranchAsync(string gitExePath, string repositoryRoot, string? branch, CancellationToken cancellationToken = default)
  {
    return Task.Run(() => ActiveNames(gitExePath, repositoryRoot, branch, cancellationToken), cancellationToken);
  }

  private static ImmutableList<string> ActiveNames(string gitExePath, string repositoryRoot, string? branch, CancellationToken cancellationToken)
  {
    ArgumentException.ThrowIfNullOrEmpty(gitExePath);
    ArgumentException.ThrowIfNullOrEmpty(repositoryRoot);

    if (string.IsNullOrEmpty(branch))
    {
      branch = RequestMainBranchName(gitExePath, repositoryRoot, cancellationToken);
    }

    return ReadGitLines(
      repositoryRoot,
      gitExePath,
      ["ls-tree", "-r", branch, "--name-only"],
      cancellationToken);
  }

  private static string RequestMainBranchName(string gitExePath, string repositoryRoot, CancellationToken cancellationToken)
  {
    const string originPrefix = "refs/remotes/origin/";

    var lines = ReadGitLines(
      repositoryRoot,
      gitExePath,
      ["symbolic-ref", "refs/remotes/origin/HEAD"],
      cancellationToken);

    foreach (var line in lines)
    {
      if (line.StartsWith(originPrefix, StringComparison.Ordinal))
      {
        return line.Substring(originPrefix.Length);
      }
    }

    throw new InvalidOperationException("repository main branch not found with `git symbolic-ref`");
  }


  public static string RequestRepositoryName(string gitExePath, string repositoryRoot)
  {
    return RepositoryName(gitExePath, repositoryRoot, CancellationToken.None);
  }

  public static Task<string> RequestRepositoryNameAsync(string gitExePath, string repositoryRoot, CancellationToken cancellationToken = default)
  {
    return Task.Run(() => RepositoryName(gitExePath, repositoryRoot, cancellationToken), cancellationToken);
  }

  private static string RepositoryName(string gitExePath, string repositoryRoot, CancellationToken cancellationToken)
  {
    ArgumentException.ThrowIfNullOrEmpty(gitExePath);
    ArgumentException.ThrowIfNullOrEmpty(repositoryRoot);

    var lines = ReadGitLines(repositoryRoot, gitExePath, ["remote", "-v"], cancellationToken);

    foreach (var line in lines)
    {
      // Supported formats:
      // origin\thttps://tfs-app.company.com/A/B/_git/giana (fetch)
      // origin\thttps://github.com/mrstefangrimm/giana.git (fetch) [blob:none]
      // origin\tgit@gitlab.A/B/giana.git (fetch)
      int tabIndex = line.IndexOf('\t');
      string urlPart = tabIndex >= 0 ? line.Substring(tabIndex + 1) : line;

      int spaceIndex = urlPart.IndexOf(' ');
      if (spaceIndex >= 0)
      {
        urlPart = urlPart.Substring(0, spaceIndex);
      }

      int lastSlash = urlPart.LastIndexOfAny(['/', '\\']);
      string lastElement = lastSlash >= 0 ? urlPart.Substring(lastSlash + 1) : urlPart;

      if (lastElement.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
      {
        return lastElement.Substring(0, lastElement.Length - 4);
      }

      if (!string.IsNullOrEmpty(lastElement))
      {
        return lastElement;
      }
    }

    throw new InvalidOperationException("repository name not found with `git remote`");
  }


  public static string CreateCloneFromUri(string gitExePath, string uri, DateTime commitsSince = default, TimeSpan timeout = default)
  {
    return CloneFromUri(gitExePath, uri, null, CancellationToken.None, commitsSince, timeout);
  }

  public static string CreateCloneFromUriFromBranch(string gitExePath, string uri, string? branch, DateTime commitsSince = default, TimeSpan timeout = default)
  {
    return CloneFromUri(gitExePath, uri, branch, CancellationToken.None, commitsSince, timeout);
  }

  public static Task<string> CreateCloneFromUriAsync(string gitExePath, string uri, CancellationToken cancellationToken = default, DateTime commitsSince = default, TimeSpan timeout = default)
  {
    return Task.Run(() => CloneFromUri(gitExePath, uri, null, cancellationToken, commitsSince, timeout), cancellationToken);
  }

  public static Task<string> CreateCloneFromUriFromBranchAsync(string gitExePath, string uri, string? branch, CancellationToken cancellationToken = default, DateTime commitsSince = default, TimeSpan timeout = default)
  {
    return Task.Run(() => CloneFromUri(gitExePath, uri, branch, cancellationToken, commitsSince, timeout), cancellationToken);
  }

  private static string CloneFromUri(string gitExePath, string uri, string? branch, CancellationToken cancellationToken, DateTime commitsSince, TimeSpan timeout)
  {
    ArgumentException.ThrowIfNullOrEmpty(gitExePath);
    ArgumentException.ThrowIfNullOrEmpty(uri);

    var tempPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
    Directory.CreateDirectory(tempPath);

    try
    {
      var args = new List<string> { "clone", "--filter=blob:none", "--no-checkout" };
      if (branch == null)
      {
        args.Add("--single-branch");
      }
      else
      {
        args.Add("--branch");
        args.Add(branch);
      }
      if (commitsSince != default)
      {
        args.Add($"--shallow-since={commitsSince.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");
      }
      args.Add(uri);
      args.Add(tempPath);

      using var cloneProcess = CreateAndStartGitProcess(tempPath, gitExePath, args);
      using var cancelRegistration = cancellationToken.Register(() => TerminateProcess(cloneProcess));

      var stdoutTask = cloneProcess.StandardOutput.ReadToEndAsync(CancellationToken.None);
      var stderrTask = cloneProcess.StandardError.ReadToEndAsync(CancellationToken.None);

      if (timeout > TimeSpan.Zero)
      {
        if (!cloneProcess.WaitForExit((int)timeout.TotalMilliseconds))
        {
          TerminateProcess(cloneProcess);
          cloneProcess.WaitForExit();
          throw new TimeoutException("git clone timed out because the commitsSince argument is too far in the past.");
        }
      }
      else
      {
        cloneProcess.WaitForExit();
      }
      cancellationToken.ThrowIfCancellationRequested();

      _ = stdoutTask.GetAwaiter().GetResult();
      string err = stderrTask.GetAwaiter().GetResult();

      if (cloneProcess.ExitCode != 0)
      {
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(err)
          ? $"git clone exited with code {cloneProcess.ExitCode}."
          : err);
      }

      return tempPath;
    }
    catch
    {
      if (Directory.Exists(tempPath))
      {
        try
        {
          Directory.Delete(tempPath, true);
        }
        catch
        {
        }
      }
      throw;
    }
  }


  private static ImmutableList<string> ReadGitLines(string workingDir, string gitExePath, IEnumerable<string> arguments, CancellationToken cancellationToken)
  {
    using var gitProcess = CreateAndStartGitProcess(workingDir, gitExePath, arguments);
    using var cancelRegistration = cancellationToken.Register(() => TerminateProcess(gitProcess));

    var stderrTask = gitProcess.StandardError.ReadToEndAsync(CancellationToken.None);
    var lines = ImmutableList.CreateBuilder<string>();

    while (gitProcess.StandardOutput.ReadLine() is { } line)
    {
      if (cancellationToken.IsCancellationRequested)
      {
        TerminateProcess(gitProcess);
        throw new OperationCanceledException(cancellationToken);
      }

      lines.Add(line);
    }

    gitProcess.WaitForExit();
    cancellationToken.ThrowIfCancellationRequested();

    string err = stderrTask.GetAwaiter().GetResult();
    if (gitProcess.ExitCode != 0)
    {
      throw new InvalidOperationException(string.IsNullOrWhiteSpace(err)
        ? $"git exited with code {gitProcess.ExitCode}."
        : err);
    }

    return lines.ToImmutable();
  }

  private static Process CreateAndStartGitProcess(string workingDir, string gitExePath, IEnumerable<string> arguments)
  {
    var startInfo = new ProcessStartInfo
    {
      FileName = gitExePath,
      WorkingDirectory = workingDir,
      CreateNoWindow = true,
      RedirectStandardError = true,
      RedirectStandardOutput = true,
      StandardOutputEncoding = Encoding.UTF8,
      StandardErrorEncoding = Encoding.UTF8,
      UseShellExecute = false
    };

    foreach (var arg in arguments)
    {
      startInfo.ArgumentList.Add(arg);
    }

    var gitProcess = new Process { StartInfo = startInfo };
    gitProcess.Start();
    return gitProcess;
  }

  private static void TerminateProcess(Process gitProcess)
  {
    try
    {
      if (!gitProcess.HasExited)
      {
        gitProcess.Kill(entireProcessTree: true);
      }
    }
    catch
    {
    }
  }

  private static bool TryParseCommitLine(string line, out CommitHeader commit)
  {
    var elements = line.Split('^');
    if (elements.Length < 4 || !DateTime.TryParse(elements[2], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
    {
      commit = default;
      return false;
    }

    string message = elements.Length == 4
      ? elements[3]
      : string.Join('^', elements, 3, elements.Length - 3);

    commit = new CommitHeader(elements[0], elements[1], date, message);
    return true;
  }

  private static bool TryParseStatusLine(string line, out string changedName)
  {
    var parts = line.Split('\t');
    // M\tnewname.txt
    // R076\toldname.txt\tnewname.txt
    if (parts.Length == 2 || parts.Length == 3)
    {
      changedName = parts[^1];
      return true;
    }

    changedName = string.Empty;
    return false;
  }

  private readonly record struct CommitHeader(string Hash, string Author, DateTime Date, string Message);
}
