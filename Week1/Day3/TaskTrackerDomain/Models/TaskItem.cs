using TaskTrackerDomain.interfaces;

namespace TaskTrackerDomain.Models;
public class TaskItem:IDisplayable
{
    private string Title{get;set;}
    private bool IsCompleted{get;set;}
    public TaskItem(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("title cant be null or empty");
        }
        Title=title;
        IsCompleted=false;
    }
    public string GetTitle()
    {
        return Title;
    }
    public void SetTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("title cant be empty or null");
        }
        Title=title;
    }
    public bool GetIsCompleted()
    {
        return IsCompleted;
    }
    public void CompleteTask()
    {
        IsCompleted=true;
    }

    public void DisplayInfo()
    {
        string status = IsCompleted?"completed":"not completed";
        Console.WriteLine($"Task: {Title}");
        Console.WriteLine($"task status is : {status}");
    }
}