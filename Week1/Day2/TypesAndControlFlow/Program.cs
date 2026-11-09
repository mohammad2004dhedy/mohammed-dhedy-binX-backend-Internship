// ----------------- TASK 1 (value and refernce types) ------------------------
int age = 22;
bool graduated = true;
char letter = 'a';

string name ="mohammed";

int[] numbers = { 1, 2, 3};

Person person1=new Person("dhedy");

Console.WriteLine(age.GetType());
Console.WriteLine(graduated.GetType());
Console.WriteLine(letter.GetType());

Console.WriteLine(name.GetType());
Console.WriteLine(numbers.GetType());
Console.WriteLine(person1.GetType());
// ------------TASK 2 (value vs reference type copy method) --------------

void ValueVsReference()
{
    int x=5;
    Person p=new Person("mohammed");

    Console.WriteLine("-------Before mutation------");
    Console.WriteLine($"the value of X is : {x}");
    Console.WriteLine($"the person name is : {p.GetName()}");

    int y=x;
    Person p2=p;

    y=20;
    p2.SetName("Ali");
    Console.WriteLine("-------After mutation------");
    Console.WriteLine($"the value of X is : {x}");
    Console.WriteLine($"the person name is : {p.GetName()}");

}
ValueVsReference();

// ------- TASK 3 (grade classifier method) --------
void GradeClassificate(int grade)
{
    char result= grade switch
    {
        >=90=> 'A',
        >=80=> 'B',
        >=70=> 'C',
        >=50 => 'D',
        _=> 'F'
    };
    Console.WriteLine($"grade is {grade} , you got {result}");
}
Console.WriteLine("-----------------------");
GradeClassificate(50);
// ------------- TASK 4 (handles null value safely) ----------------
Console.WriteLine("Enter your major : ");
string? major = Console.ReadLine();

if (string.IsNullOrWhiteSpace(major))
{
    Console.WriteLine("you didnot enter the major name !");
}else
{
    Console.WriteLine($"your major name is {major}");
    Console.WriteLine($"major length is : {major.Length}");
}
// -----------------------------


public class Person
{
    private string Name {get;set;}
    public Person(string name)
    {
        Name=name;
    }
    public string GetName()
    {
        return Name;
    }
    public void SetName(string name)
    {
        Name=name;
    }
}