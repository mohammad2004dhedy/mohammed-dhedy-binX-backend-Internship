using System.Diagnostics;
Console.WriteLine("sequantial execution--------");
Stopwatch stopwatch = Stopwatch.StartNew();

// -----------------task2---------------
string databaseResult=await GetDatabaseDataAsync(CancellationToken.None);
string apiResult=await GetApiDataAsync();
string fileResult=await GetFileDataAsync();

stopwatch.Stop();
Console.WriteLine(databaseResult);
Console.WriteLine(apiResult);
Console.WriteLine(fileResult);

Console.WriteLine($"sequantial execution time is : {stopwatch.Elapsed.TotalSeconds:F2} seconds");

// ------------task3-------------------
Console.WriteLine("concurrent execution--------");

stopwatch.Restart();
Task<string> databaseTask=GetDatabaseDataAsync(CancellationToken.None);
Task<string> apiTask=GetApiDataAsync();
Task<string> fileTask=GetFileDataAsync();

string[] results=await Task.WhenAll(databaseTask,apiTask,fileTask);
stopwatch.Stop();
foreach(string result in results)
{
    Console.WriteLine(result);
}
Console.WriteLine($"concurrent execution time is : {stopwatch.Elapsed.TotalSeconds:F2} seconds");

// ---------------task4-----------------
Console.WriteLine("------CancellationToken demo");
using CancellationTokenSource cancellationSource=new();
cancellationSource.CancelAfter(1000);
try
{
    string result=await GetDatabaseDataAsync(cancellationSource.Token);
    Console.WriteLine(result);
}
catch (OperationCanceledException)
{
    Console.WriteLine("database operation cancelled before completion");
}

// ------------------------------------Task1-------------------------------------------------
static async Task<string> GetDatabaseDataAsync(CancellationToken cancellationToken)
{
    Console.WriteLine("Loading data from database..");
    await Task.Delay(3000,cancellationToken);
    return "database data loaded correctly :)";
}
static async Task<string> GetApiDataAsync()
{
    Console.WriteLine("loading data from api...");
    await Task.Delay(2000);
    return "api data loaded correctly :)";
}

static async Task<string> GetFileDataAsync()
{
    Console.WriteLine("loading data from file ...");
    await Task.Delay(1000);
    return "file data loaded correctly :)";
}