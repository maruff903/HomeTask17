using System.Net.NetworkInformation;

namespace task1;

public class Circle : Shape
{
    private double _radius { get; set; }
    private const double PI = 3.14;

    public Circle(double raduis)
    {
        _radius = raduis;
    }

    public override double CalculateArea()
    {
        return PI * (_radius * _radius);
    }
    public override void PrintDescription()
    {
        System.Console.WriteLine("This is a circle");
    }


}
