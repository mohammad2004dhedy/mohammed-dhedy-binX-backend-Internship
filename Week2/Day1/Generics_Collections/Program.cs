using TaskTrackerDomain.Models;

Repositry<User> userRepo=new Repositry<User>();
Repositry<TaskItem> TasksRepo=new Repositry<TaskItem>();
userRepo.Add(new User("mohammed dhedy"));
userRepo.Add(new User("yasser mohammed"));

TasksRepo.Add(new TaskItem("eat"));
TasksRepo.Add(new TaskItem("shower"));
TasksRepo.Add(new TaskItem("sleep"));
TasksRepo.Add(new TaskItem("pray"));

Console.WriteLine($"users count is : {userRepo.GetAll().Count}");
Console.WriteLine($"Tasks count is : {TasksRepo.GetAll().Count}");

var result=userRepo.Find(x=>x.GetName().ToUpper().StartsWith("Y"));
Console.WriteLine(result!=null?$"the user name starts with y is : {result.GetName()}":"no user found");

// where T : class it add constraints on the type that the class recieve 
// in this case , the constraint is that the type should be a reference type
// such as string ,class
public class Repositry<T> where T : class
{
    private List<T> Items;
    public Repositry()
    {
        Items=new List<T>();
    }
    public void Add(T item)
    {
        Items.Add(item);
    }
    public IReadOnlyList<T> GetAll()
    {
        return Items.AsReadOnly();
    }
    
    // '?' in the return type to inform that that find could not find a match and return null
    public T? Find(Predicate<T> match)
    {
        return Items.Find(match);
    }
    
}