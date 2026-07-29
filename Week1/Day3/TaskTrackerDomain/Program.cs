using TaskTrackerDomain.Models;
using TaskTrackerDomain.interfaces;
using TaskTrackerDomain.DTOs;
void ShowInfo(IDisplayable displayable)
{
    displayable.DisplayInfo();
}
User user1=new User("dhedy");
CreateTaskRequset req=new CreateTaskRequset(Title:"eat");
TaskItem task=new TaskItem(req.Title);
user1.AddTask(task);

ShowInfo(user1);
Console.WriteLine("-----------------");
ShowInfo(task);
