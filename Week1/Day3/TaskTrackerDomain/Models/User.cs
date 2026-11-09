using TaskTrackerDomain.interfaces;

namespace TaskTrackerDomain.Models;
public class User:IDisplayable
{
    private string Name {get;set;}
    private List<TaskItem> Tasks{get;set;}
    public User(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("the user name cant be null or empty");
        }
        Name=name;
        Tasks=new List<TaskItem>();
    }
    public string GetName()
    {
        return Name;
    }
    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("the user name cant be null or empty");
        }
    }
    public void AddTask(TaskItem task)
    {
        //في الكونستركترر لتاسك ايتم منعت التايتل يكون نل , ولكن التاسك نفسه ممكن يكون نل
        if(task is null)
        {
            throw new ArgumentException("the task cant be null");
        }
        Tasks.Add(task);
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"User name is : {Name}");
        Console.WriteLine($"the user {Name} has ' {Tasks.Count} ' tasks");
    }
}