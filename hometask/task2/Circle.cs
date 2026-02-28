namespace task2;

public class Circle : Shape
{
    protected double _radius;
    protected const double PI = 3.14;

    public Circle(double radius, Location location)
        : base(location)
    {
        _radius = radius;
    }

    public override double Area()
    {
        return Math.PI * _radius * _radius;
    }

    public override double Perimeter()
    {
        return 2 * PI * _radius;
    }

    public override string ToString()
    {
        return $"Circle: radius ={_radius}, {base.ToString()}";
    }
}
