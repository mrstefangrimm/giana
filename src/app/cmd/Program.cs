using Giana.Api.Load;
using Giana.App.Shared;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;

const string gitExePathEnvName = "GitExePath";

var cmdLineArgs = Environment.GetCommandLineArgs().ToList();

int idxHelp = Math.Max(cmdLineArgs.IndexOf("-h"), cmdLineArgs.IndexOf("--help"));
if (idxHelp > 0)
{
  Console.WriteLine("usage: Giana.Cmd.App.[bat|sh] [(-q | --query-file) <filename>] [(-o | output-file) <filename>]");
  Console.WriteLine();
  Console.WriteLine("--query-file\tjson file with the query arguments. By default, query.json for the bin folder is used.");
  Console.WriteLine("--output-file\tcsv filename for the results. By default, the results are written to the standard output.");

  return;
}

var beforeExecution = DateTime.Now;

string gitExePath = Environment.GetEnvironmentVariable(gitExePathEnvName);
if (string.IsNullOrEmpty(gitExePath))
{
  Console.WriteLine($"environment variable '{gitExePathEnvName}' not found.");
  return;
}

if (!File.Exists(gitExePath))
{
  Console.WriteLine($"File '{gitExePath}' defined with environment variable '{gitExePathEnvName}' not found.");
  return;
}

string queryFilename;
TextWriter outputWriter = null;
bool ownsOutputWriter = false;

using var defer = new Defer(() =>
{
  if (outputWriter != null)
  {
    outputWriter.Flush();
    if (ownsOutputWriter)
    {
      outputWriter.Dispose();
    }
  }
});

int idxQueryFile = Math.Max(cmdLineArgs.IndexOf("-q"), cmdLineArgs.IndexOf("--query-file"));
if (idxQueryFile > 0 && cmdLineArgs.Count > idxQueryFile + 1)
{
  queryFilename = cmdLineArgs[idxQueryFile + 1];
  if (!File.Exists(queryFilename))
  {
    Console.WriteLine($"File '{queryFilename}' defined with the command line argument '{cmdLineArgs[idxQueryFile]}' not found.");
    return;
  }
}
else
{
  var cwd = Directory.GetCurrentDirectory();
  queryFilename = Path.Combine(cwd, "query.json");

  if (!File.Exists(queryFilename))
  {
    Console.WriteLine($"File '{queryFilename}' not found. Define a query-file with `--query-file` ");
    return;
  }
}

int idxOutputFile = Math.Max(cmdLineArgs.IndexOf("-o"), cmdLineArgs.IndexOf("--output-file"));
if (idxOutputFile > 0 && cmdLineArgs.Count > idxOutputFile + 1)
{
  try
  {
    var outputStream = File.Open(cmdLineArgs[idxOutputFile + 1], FileMode.Create);
    outputWriter = new StreamWriter(outputStream);
    ownsOutputWriter = true;
  }
  catch
  {
    Console.WriteLine($"Failed to create output file {cmdLineArgs[idxOutputFile + 1]} defined with the command line argument '{cmdLineArgs[idxOutputFile]}'.");
    return;
  }
}
else
{
  outputWriter = Console.Out;
}

if (!File.Exists(queryFilename))
{
  throw new FileNotFoundException(queryFilename);
}

using StreamReader jsonReader = new StreamReader(queryFilename);
var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};
var query = await JsonSerializer.DeserializeAsync<Query>(jsonReader.BaseStream, jsonOptions);
jsonReader.Close();

if (query == null)
{
  Console.Error.WriteLine($"Failed to deserialize query file '{queryFilename}'.");
  return;
}

var routine = query.CreateRoutine();

await routine.ExecuteAsync(gitExePath, outputWriter, TimeSpan.FromSeconds(100));

var afterExecution = DateTime.Now;

var statusWriter = ownsOutputWriter ? Console.Out : Console.Error;
statusWriter.WriteLine();
statusWriter.WriteLine($"Processing time: {(afterExecution - beforeExecution).TotalSeconds} sec.");
