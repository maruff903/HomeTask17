
using task2;

Shape rect = new Rectangle(5, 3, new Location(1, 2));
Shape circle = new Circle(4, new Location(0, 0));

Console.WriteLine(rect);
Console.WriteLine($"Area: {rect.Area()}, Perimeter: {rect.Perimeter()}");

Console.WriteLine();

Console.WriteLine(circle);
Console.WriteLine($"Area: {circle.Area()}, Perimeter: {circle.Perimeter()}");