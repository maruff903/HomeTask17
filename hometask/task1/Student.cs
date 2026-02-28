namespace task1;

public class Student: Person
{
    public void Study()
    {
        System.Console.WriteLine("I'm styding");
    }
    public void ShowAge()
    {
        System.Console.WriteLine($"My age is: {Age} years old");
    }
}
