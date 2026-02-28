
IDevice lamp = new Lamp(50);
IDevice thermostat = new Thermostat(22);
IDevice doorLock = new Lock();

lamp.TurnOn();
thermostat.TurnOn();
doorLock.TurnOn();

Console.WriteLine();

((Lamp)lamp).ChangeBrightness(80);
((Thermostat)thermostat).SetTemperature(25);
((Lock)doorLock).Status();

Console.WriteLine();

lamp.TurnOff();
thermostat.TurnOff();
doorLock.TurnOff();


public interface IDevice
{
    void TurnOn();
    void TurnOff();
}


public class Lamp : IDevice
{
    public int Brightness { get; set; }

    public Lamp(int brightness)
    {
        Brightness = brightness;
    }

    public void TurnOn()
    {
        Console.WriteLine("Lamp is ON");
    }

    public void TurnOff()
    {
        Console.WriteLine("Lamp is OFF");
    }

    public void ChangeBrightness(int value)
    {
        Brightness = value;
        Console.WriteLine($"Brightness set to {Brightness}");
    }
}


public class Thermostat : IDevice
{
    public double Temperature { get; set; }

    public Thermostat(double temp)
    {
        Temperature = temp;
    }

    public void TurnOn()
    {
        Console.WriteLine("Thermostat is ON");
    }

    public void TurnOff()
    {
        Console.WriteLine("Thermostat is OFF");
    }

    public void SetTemperature(double temp)
    {
        Temperature = temp;
        Console.WriteLine($"Temperature set to {Temperature}");
    }
}


public class Lock : IDevice
{
    public bool IsLocked { get; private set; }

    public void TurnOn()
    {
        IsLocked = true;
        Console.WriteLine("Lock is CLOSED");
    }

    public void TurnOff()
    {
        IsLocked = false;
        Console.WriteLine("Lock is OPEN");
    }

    public void Status()
    {
        Console.WriteLine(IsLocked ? "Locked" : "Unlocked");
    }
}





