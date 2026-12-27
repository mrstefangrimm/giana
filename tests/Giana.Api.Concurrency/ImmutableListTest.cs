using System.Collections.Immutable;
using Giana.Api.Core;

namespace Giana.Api.Concurrency;

/// <summary>
/// "lock" is required if `AddRange` is called.
/// </summary>
public class ImmutableListTest
{
  private readonly Random _random = new Random();
  private static readonly System.Threading.Lock SyncLock = new();

  [Fact]
  public async Task AddRange_CalledFromDifferentTasks_ItemsAreNotMixed()
  {
    var mergedRecords = ImmutableList.Create<GitLogRecord>();

    var tasks = new Task<IImmutableList<GitLogRecord>>[100];
    for (int i = 0; i < tasks.Length; i++)
    {
      var j = i;
      var task = new Task<IImmutableList<GitLogRecord>>(() =>
      {
        return CreateItems($"task{j}");
      });
      task.GetAwaiter().OnCompleted(() =>
      {
        lock (SyncLock)
        {
          mergedRecords = mergedRecords.AddRange(task.Result);
        }
      });
      tasks[i] = task;
    }

    for (int i = 0; i < tasks.Length; i++)
    {
      tasks[i].Start();
    }

    await Task.WhenAll(tasks);

    // Wait for the OnCompleted event handlers
    await Task.Delay(1000, TestContext.Current.CancellationToken);

    Assert.Equal(tasks.Length * 10, mergedRecords.Count);

    for (int i = 0; i < tasks.Length * 10; i++)
    {
      Assert.Equal(i % 10, int.Parse(mergedRecords[i].Commit));
    }
  }

  private IImmutableList<GitLogRecord> CreateItems(string taskName)
  {
    var items = new List<GitLogRecord>();
    for (int i = 0; i < 10; i++)
    {
      items.Add(new GitLogRecord(taskName, string.Empty, $"{i}", string.Empty, string.Empty, DateTime.Now));
    }
    Thread.Sleep(_random.Next(20));

    return items.ToImmutableList();
  }
}
