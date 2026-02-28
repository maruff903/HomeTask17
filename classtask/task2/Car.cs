namespace task2;

public class Car : IMovable
{
    private string _color { get; set; } = "";
    private double _speed { get; set; }
    private string _model { get; set; } = "";

    public Car(string color, double speed, string model)
    {
        _color = color;
        _speed = speed;
        _model = model;
    }


    void IMovable.MoveLeft()
    {
        System.Console.WriteLine("Машина движется влево");
    }

    void IMovable.MoveRight()
    {
        System.Console.WriteLine("Машина движется вправо");
    }

}
