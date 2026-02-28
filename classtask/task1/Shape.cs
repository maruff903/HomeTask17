namespace task1;

public abstract class Shape
{
    private string _description { get; set; } = "";

    public abstract double CalculateArea();
    public virtual void PrintDescription()
    {
        System.Console.WriteLine("This is abstract class shape");
    }

}
