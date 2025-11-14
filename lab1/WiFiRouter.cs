public class WiFiRouter : NetworkEquipment
{
    private int portCount;
    private double frequency;
    private int maxSpeed;
    private bool hasUSBPort;

    public WiFiRouter() : this("Unknown", "Unknown", 0, 2020, 4, 2.4, 100, false) { }

    public WiFiRouter(string model, string manufacturer, decimal price, int releaseYear,
                     int portCount, double frequency, int maxSpeed, bool hasUSBPort)
        : base(model, manufacturer, price, releaseYear)
    {
        this.portCount = portCount;
        this.frequency = frequency;
        this.maxSpeed = maxSpeed;
        this.hasUSBPort = hasUSBPort;

        if (portCount < 1 || portCount > 16) this.portCount = 4;
        if (frequency < 1.0 || frequency > 6.0) this.frequency = 2.4;
        if (maxSpeed < 10 || maxSpeed > 10000) this.maxSpeed = 100;
    }

    public override void PrintInfo()
    {
        Console.WriteLine("=== Wi-Fi Роутер ===");
        base.PrintInfo();
        Console.WriteLine($"Количество портов: {portCount}");
        Console.WriteLine($"Частота: {frequency} GHz");
        Console.WriteLine($"Макс. скорость: {maxSpeed} Mbps");
        Console.WriteLine($"USB порт: {(hasUSBPort ? "Yes" : "No")}");
    }

    public int PortCount
    {
        get { return portCount; }
        set { if (value >= 1 && value <= 16) portCount = value; }
    }

    public double Frequency
    {
        get { return frequency; }
        set { if (value >= 1.0 && value <= 6.0) frequency = value; }
    }
    public int MaxSpeed
    {
        get { return maxSpeed; }
        set { if (value >= 10 && value <= 10000) maxSpeed = value; }
    }

    public bool HasUSBPort
    {
        get { return hasUSBPort; }
        set { hasUSBPort = value; }
    }
}
