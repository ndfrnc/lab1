public class Switch : NetworkEquipment
{
    private int portCount;
    private int speed;
    private bool managed;
    private string macTableSize;

    public Switch() : this("Unknown", "Unknown", 0, 2020, 8, 100, false, "1K") { }

    public Switch(string model, string manufacturer, decimal price, int releaseYear,
                 int portCount, int speed, bool managed, string macTableSize)
        : base(model, manufacturer, price, releaseYear)
    {
        this.portCount = portCount;
        this.speed = speed;
        this.managed = managed;
        this.macTableSize = macTableSize;

        if (portCount < 4 || portCount > 48) this.portCount = 8;
        if (speed < 10 || speed > 100000) this.speed = 100;
        if (macTableSize.Length < 1) this.macTableSize = "1K";
    }
    public override void PrintInfo()
    {
        Console.WriteLine("=== Сетевой коммутатор ===");
        base.PrintInfo();
        Console.WriteLine($"Количество портов: {portCount}");
        Console.WriteLine($"Скорость: {speed} Mbps");
        Console.WriteLine($"Управляемый: {(managed ? "Yes" : "No")}");
        Console.WriteLine($"Размер MAC таблицы: {macTableSize}");
    }

    public int PortCount
    {
        get { return portCount; }
        set { if (value >= 4 && value <= 48) portCount = value; }
    }

    public int Speed
    {
        get { return speed; }
        set { if (value >= 10 && value <= 100000) speed = value; }
    }
    public bool Managed
    {
        get { return managed; }
        set { managed = value; }
    }

    public string MACTableSize
    {
        get { return macTableSize; }
        set { if (value.Length >= 1) macTableSize = value; }
    }
}
