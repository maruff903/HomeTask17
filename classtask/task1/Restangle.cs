namespace task1;

public class Restangle : Shape
{
    private double _length { get; set; }
    private double _width { get; set; }

    public Restangle(double length, double width)
    {
        _length = length;
        _width = width;
    }


    public override void PrintDescription()
    {
        System.Console.WriteLine("This is a Shape");
    }

    public override double CalculateArea()
    {
        return _length * _width;
    }

}
