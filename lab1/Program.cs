using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    private static List<NetworkEquipment> devices = new List<NetworkEquipment>();

    static void Main(string[] args)
    {
        Console.WriteLine("=== Система управления сетевым оборудованием ===");

        char choice;
        do
        {
            ShowMainMenu();
            choice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            switch (choice)
            {
                case '1':
                    PrintDevices(devices);
                    break;
                case '2':
                    AddNetworkEquipment(devices);
                    break;
                case '3':
                    AddWiFiRouter(devices);
                    break;
                case '4':
                    AddSwitch(devices);
                    break;
                case '0':
                    Console.WriteLine("Выход из программы...");
                    break;
                default:
                    Console.WriteLine("Некорректный ввод, пробуйте снова.");
                    break;
            }

            Console.WriteLine();

        } while (choice != '0');

        devices.Clear();
        Console.WriteLine("Программа завершена. Память освобождена.");
    }

    static void ShowMainMenu()
    {
        Console.WriteLine("=== Главное меню ===");
        Console.WriteLine("1 - Вывести все устройства");
        Console.WriteLine("2 - Добавить сетевое оборудование");
        Console.WriteLine("3 - Добавить Wi-Fi роутер");
        Console.WriteLine("4 - Добавить коммутатор");
        Console.WriteLine("0 - Выход");
        Console.Write("Выберите действие: ");
    }

    static void PrintDevices(List<NetworkEquipment> devicesList)
    {
        Console.WriteLine("\n=== Список сетевого оборудования ===");

        if (devicesList.Count == 0)
        {
            Console.WriteLine("Устройства не найдены.");
            return;
        }

        for (int i = 0; i < devicesList.Count; i++)
        {
            Console.WriteLine($"\n--- Устройство #{i + 1} ---");
            devicesList[i].PrintInfo();
        }

        Console.WriteLine($"\nВсего устройств: {devicesList.Count}");
    }

    static void AddNetworkEquipment(List<NetworkEquipment> devicesList)
    {
        Console.WriteLine("\n=== Добавление сетевого оборудования ===");

        try
        {
            Console.Write("Модель: ");
            string model = Console.ReadLine();

            Console.Write("Производитель: ");
            string manufacturer = Console.ReadLine();

            Console.Write("Цена ($): ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Год выпуска: ");
            int year = int.Parse(Console.ReadLine());

            NetworkEquipment equipment = new NetworkEquipment(model, manufacturer, price, year);
            devicesList.Add(equipment);

            Console.WriteLine(" Сетевое оборудование успешно добавлено!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при добавлении: {ex.Message}");
        }
    }

    static void AddWiFiRouter(List<NetworkEquipment> devicesList)
    {
        Console.WriteLine("\n=== Добавление Wi-Fi роутера ===");

        try
        {
            Console.Write("Модель: ");
            string model = Console.ReadLine();

            Console.Write("Производитель: ");
            string manufacturer = Console.ReadLine();

            Console.Write("Цена ($): ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Год выпуска: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write("Количество портов: ");
            int ports = int.Parse(Console.ReadLine());

            Console.Write("Частота (ГГц): ");
            double freq = double.Parse(Console.ReadLine());

            Console.Write("Макс. скорость (Мбит/с): ");
            int speed = int.Parse(Console.ReadLine());

            Console.Write("Наличие USB порта (true/false): ");
            bool usb = bool.Parse(Console.ReadLine());

            WiFiRouter router = new WiFiRouter(model, manufacturer, price, year, ports, freq, speed, usb);
            devicesList.Add(router);

            Console.WriteLine(" Wi-Fi роутер успешно добавлен!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при добавлении: {ex.Message}");
        }
    }

    static void AddSwitch(List<NetworkEquipment> devicesList)
    {
        Console.WriteLine("\n=== Добавление коммутатора ===");

        try
        {
            Console.Write("Модель: ");
            string model = Console.ReadLine();

            Console.Write("Производитель: ");
            string manufacturer = Console.ReadLine();

            Console.Write("Цена ($): ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Год выпуска: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write("Количество портов: ");
            int ports = int.Parse(Console.ReadLine());

            Console.Write("Скорость (Мбит/с): ");
            int speed = int.Parse(Console.ReadLine());

            Console.Write("Управляемый (true/false): ");
            bool managed = bool.Parse(Console.ReadLine());

            Console.Write("Размер MAC таблицы: ");
            string macTable = Console.ReadLine();

            Switch networkSwitch = new Switch(model, manufacturer, price, year, ports, speed, managed, macTable);
            devicesList.Add(networkSwitch);

            Console.WriteLine(" Коммутатор успешно добавлен!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при добавлении: {ex.Message}");
        }
    }
}