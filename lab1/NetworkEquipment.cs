using System;
using System.Collections.Generic;

public class NetworkEquipment
{
    private string model;
    private string manufacturer;
    private decimal price;
    private int releaseYear;

    public NetworkEquipment() : this("Unknown", "Unknown", 0, 2020) { }

    public NetworkEquipment(string model, string manufacturer, decimal price, int releaseYear)
    {
        this.model = model;
        this.manufacturer = manufacturer;
        this.price = price;
        this.releaseYear = releaseYear;

        if (model.Length <= 1) this.model = "Unknown";
        if (manufacturer.Length <= 1) this.manufacturer = "Unknown";
        if (price < 0 || price > 1000000) this.price = 0;
        if (releaseYear < 1990 || releaseYear > 2025) this.releaseYear = 2020;
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine("=== Сетевое оборудование ===");
        Console.WriteLine($"Модель: {model}");
        Console.WriteLine($"Производитель: {manufacturer}");
        Console.WriteLine($"Цена: ${price}");
        Console.WriteLine($"Год выпуска: {releaseYear}");
    }

    public string Model
    {
        get { return model; }
        set { if (value.Length > 1) model = value; }
    }

    public string Manufacturer
    {
        get { return manufacturer; }
        set { if (value.Length > 1) manufacturer = value; }
    }
    public decimal Price
    {
        get { return price; }
        set { if (value >= 0 && value <= 1000000) price = value; }
    }

    public int ReleaseYear
    {
        get { return releaseYear; }
        set { if (value >= 1990 && value <= 2025) releaseYear = value; }
    }
}


