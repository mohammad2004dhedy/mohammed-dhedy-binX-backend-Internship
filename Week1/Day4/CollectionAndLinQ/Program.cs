using TaskTrackerDomain.Models;

// 1
List<TaskItem> tasks = new List<TaskItem>
{
    new TaskItem("study"),
    new TaskItem("eat"),
    new TaskItem("work"),
    new TaskItem("pray"),
    new TaskItem("play"),
    new TaskItem("read book"),
    new TaskItem("sleep"),
    new TaskItem("running")
};
// make objects different
tasks[0].CompleteTask();
tasks[1].CompleteTask();
tasks[4].CompleteTask();

// 2 , get completed tasks
List<TaskItem> CompletedTasks=tasks.Where(task=>task.GetIsCompleted()==true).ToList();
Console.WriteLine("Completed tasks : ");
foreach (TaskItem task in CompletedTasks)
{
    Console.WriteLine(task.GetTitle());
}

// tasks projection
List<string> taskTitles=tasks.Select(task=>task.GetTitle()).ToList();
Console.WriteLine("\n Task Titles : ");

foreach(string title in taskTitles)
{
    Console.WriteLine(title);
}

// aggrefation count tasks
int taskCount =tasks.Count();
Console.WriteLine($"number of tasks : is {taskCount}");

//3 call the async method
string result=await LoadTasksAsync();
Console.WriteLine($"\n{result}");

// handle risky operation (the input could be null, but the tray deal with it as it will never be a null)
Console.WriteLine("enter your age : ");
string?input=Console.ReadLine();

try
{
    int age=int.Parse(input!);
}
catch(FormatException)
{
    Console.WriteLine("invalid input, enter number");
}

static async Task<string> LoadTasksAsync()
{
    Console.WriteLine("\nLoading tasks....");
    await Task.Delay(2000);
    return "Tasks loaded successfully";
}