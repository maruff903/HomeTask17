namespace task2;

public abstract class Shape
{
    protected Location c;

    public Shape(Location location)
    {
        c = location;
    }

    public abstract double Area();
    public abstract double Perimeter();

    public override string ToString()
    {
        return $"Location: {c}";
    }
}
