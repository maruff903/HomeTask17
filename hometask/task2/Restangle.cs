
namespace task2;

public class Restangle : Shape
{
    protected double _width { get; set; }
    protected double _height { get; set; }

    public Restangle(double width, double height, Location location) : base(location)
    {
        _width = width;
        _height = height;
    }

    public override double Area()
    {
        return _width * _height;
    }

    public override double Perimeter()
    {
        return 2 * (_width + _height);
    }

    public override string ToString()
    {
        return $"Rectangle: sides=({_width}, {_height})";
    }
}
