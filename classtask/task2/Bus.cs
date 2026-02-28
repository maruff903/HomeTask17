namespace task2;

public class Bus : IMovable
{
    private string _color { get; set; } = "";
    private double _speed { get; set; }
    private string _model { get; set; } = "";

    public Bus(string color, double speed, string model)
    {
        _color = color;
        _speed = speed;
        _model = model;
    }

    public void MoveLeft()
    {
        System.Console.WriteLine("Машина движется влево");
    }

    public void MoveRight()
    {
        System.Console.WriteLine("Машина движется вправо");
    }

}
