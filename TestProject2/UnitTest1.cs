using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NetworkEquipmentTests
{
    [TestClass]
    public class NetworkEquipmentTest
    {
        [TestMethod]
        // Проверка пустого конструктора
        public void EmptyConstructorNetworkEquipmentTest()
        {
            // Исходные данные
            string modelExpected = "Unknown";
            string manufacturerExpected = "Unknown";
            decimal priceExpected = 0;
            int releaseYearExpected = 2020;

            // Получение значения с помощью тестируемого метода
            NetworkEquipment actual = new NetworkEquipment();

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(modelExpected, actual.Model);
            Assert.AreEqual(manufacturerExpected, actual.Manufacturer);
            Assert.AreEqual(priceExpected, actual.Price);
            Assert.AreEqual(releaseYearExpected, actual.ReleaseYear);
        }

        [TestMethod]
        // Проверка конструктора с параметрами
        public void ConstructorNetworkEquipmentTest()
        {
            // Исходные данные
            string modelExpected = "Cisco 2900";
            string manufacturerExpected = "Cisco";
            decimal priceExpected = 1500;
            int releaseYearExpected = 2022;

            // Получение значения с помощью тестируемого метода
            NetworkEquipment actual = new NetworkEquipment(modelExpected, manufacturerExpected, priceExpected, releaseYearExpected);

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(modelExpected, actual.Model);
            Assert.AreEqual(manufacturerExpected, actual.Manufacturer);
            Assert.AreEqual(priceExpected, actual.Price);
            Assert.AreEqual(releaseYearExpected, actual.ReleaseYear);
        }

        [TestMethod]
        public void PrintInfoNetworkEquipmentTest()
        {
            // Исходные данные
            string line1 = "=== Сетевое оборудование ===";
            string line2 = "Модель: Cisco 2900";
            string line3 = "Производитель: Cisco";
            string line4 = "Цена: $1500";
            string line5 = "Год выпуска: 2022";

            NetworkEquipment device = new NetworkEquipment("Cisco 2900", "Cisco", 1500, 2022);

            // Сохраняем то, что выводится в консоль
            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter); // Перенаправляем вывод консоли

            // Получение значения с помощью тестируемого метода
            device.PrintInfo();
            string output = stringWriter.ToString();

            // Сравнение ожидаемого результата с полученным
            StringAssert.Contains(output, line1);
            StringAssert.Contains(output, line2);
            StringAssert.Contains(output, line3);
            StringAssert.Contains(output, line4);
            StringAssert.Contains(output, line5);
        }

        [TestMethod]
        public void SetModelTest()
        {
            NetworkEquipment actual = new NetworkEquipment();

            // Исходные данные
            string expected = "New Model";

            // Получение значения с помощью тестируемого метода
            actual.Model = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.Model);
        }

        [TestMethod]
        public void SetManufacturerTest()
        {
            NetworkEquipment actual = new NetworkEquipment();

            // Исходные данные
            string expected = "New Manufacturer";

            // Получение значения с помощью тестируемого метода
            actual.Manufacturer = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.Manufacturer);
        }

        [TestMethod]
        public void SetPriceTest()
        {
            NetworkEquipment actual = new NetworkEquipment();

            // Исходные данные
            decimal expected = 999.99m;

            // Получение значения с помощью тестируемого метода
            actual.Price = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.Price);
        }

        [TestMethod]
        public void SetReleaseYearTest()
        {
            NetworkEquipment actual = new NetworkEquipment();

            // Исходные данные
            int expected = 2023;

            // Получение значения с помощью тестируемого метода
            actual.ReleaseYear = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.ReleaseYear);
        }
    }

    [TestClass]
    public class WiFiRouterTest
    {
        [TestMethod]
        public void EmptyConstructorWiFiRouterTest()
        {
            // Исходные данные
            string modelExpected = "Unknown";
            string manufacturerExpected = "Unknown";
            decimal priceExpected = 0;
            int releaseYearExpected = 2020;
            int portCountExpected = 4;
            double frequencyExpected = 2.4;
            int maxSpeedExpected = 100;
            bool hasUSBPortExpected = false;

            // Получение значения с помощью тестируемого метода
            WiFiRouter actual = new WiFiRouter();

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(modelExpected, actual.Model);
            Assert.AreEqual(manufacturerExpected, actual.Manufacturer);
            Assert.AreEqual(priceExpected, actual.Price);
            Assert.AreEqual(releaseYearExpected, actual.ReleaseYear);
            Assert.AreEqual(portCountExpected, actual.PortCount);
            Assert.AreEqual(frequencyExpected, actual.Frequency);
            Assert.AreEqual(maxSpeedExpected, actual.MaxSpeed);
            Assert.AreEqual(hasUSBPortExpected, actual.HasUSBPort);
        }

        [TestMethod]
        public void ConstructorWiFiRouterTest()
        {
            // Исходные данные
            string modelExpected = "Archer C7";
            string manufacturerExpected = "TP-Link";
            decimal priceExpected = 120;
            int releaseYearExpected = 2023;
            int portCountExpected = 4;
            double frequencyExpected = 2.4;
            int maxSpeedExpected = 300;
            bool hasUSBPortExpected = true;

            // Получение значения с помощью тестируемого метода
            WiFiRouter actual = new WiFiRouter(modelExpected, manufacturerExpected, priceExpected,
                releaseYearExpected, portCountExpected, frequencyExpected, maxSpeedExpected, hasUSBPortExpected);

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(modelExpected, actual.Model);
            Assert.AreEqual(manufacturerExpected, actual.Manufacturer);
            Assert.AreEqual(priceExpected, actual.Price);
            Assert.AreEqual(releaseYearExpected, actual.ReleaseYear);
            Assert.AreEqual(portCountExpected, actual.PortCount);
            Assert.AreEqual(frequencyExpected, actual.Frequency);
            Assert.AreEqual(maxSpeedExpected, actual.MaxSpeed);
            Assert.AreEqual(hasUSBPortExpected, actual.HasUSBPort);
        }

        [TestMethod]
        public void PrintInfoWiFiRouterTest()
        {
            // Исходные данные
            string[] expectedLines = {
                "=== Wi-Fi Роутер ===",
                "Модель: Archer C7",
                "Производитель: TP-Link",
                "Цена: $120",
                "Год выпуска: 2023",
                "Количество портов: 4",
                "Макс. скорость: 300 Mbps",
                "USB порт: Yes"
            };

            WiFiRouter router = new WiFiRouter("Archer C7", "TP-Link", 120, 2023, 4, 2.4, 300, true);

            // Сохраняем то, что выводится в консоль
            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            // Получение значения с помощью тестируемого метода
            router.PrintInfo();
            string output = stringWriter.ToString();

            // Проверяем наличие всех ожидаемых строк в выводе
            foreach (string expectedLine in expectedLines)
            {
                StringAssert.Contains(output, expectedLine, $"Отсутствует строка: {expectedLine}");
            }

            // Гибкая проверка частоты
            Assert.IsTrue(output.Contains("2.4") || output.Contains("2,4") || output.Contains("2.4 GHz") || output.Contains("2,4 GHz"),
                "Частота должна содержать значение 2.4 GHz");
        }

        [TestMethod]
        public void SetPortCountTest()
        {
            WiFiRouter actual = new WiFiRouter();

            // Исходные данные
            int expected = 8;

            // Получение значения с помощью тестируемого метода
            actual.PortCount = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.PortCount);
        }

        [TestMethod]
        public void SetFrequencyTest()
        {
            WiFiRouter actual = new WiFiRouter();

            // Исходные данные
            double expected = 5.0;

            // Получение значения с помощью тестируемого метода
            actual.Frequency = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.Frequency);
        }

        [TestMethod]
        public void SetMaxSpeedTest()
        {
            WiFiRouter actual = new WiFiRouter();

            // Исходные данные
            int expected = 1000;

            // Получение значения с помощью тестируемого метода
            actual.MaxSpeed = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.MaxSpeed);
        }

        [TestMethod]
        public void SetHasUSBPortTest()
        {
            WiFiRouter actual = new WiFiRouter();

            // Исходные данные
            bool expected = true;

            // Получение значения с помощью тестируемого метода
            actual.HasUSBPort = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.HasUSBPort);
        }

        
    }

    [TestClass]
    public class SwitchTest
    {
        [TestMethod]
        public void EmptyConstructorSwitchTest()
        {
            // Исходные данные
            string modelExpected = "Unknown";
            string manufacturerExpected = "Unknown";
            decimal priceExpected = 0;
            int releaseYearExpected = 2020;
            int portCountExpected = 8;
            int speedExpected = 100;
            bool managedExpected = false;
            string macTableSizeExpected = "1K";

            // Получение значения с помощью тестируемого метода
            Switch actual = new Switch();

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(modelExpected, actual.Model);
            Assert.AreEqual(manufacturerExpected, actual.Manufacturer);
            Assert.AreEqual(priceExpected, actual.Price);
            Assert.AreEqual(releaseYearExpected, actual.ReleaseYear);
            Assert.AreEqual(portCountExpected, actual.PortCount);
            Assert.AreEqual(speedExpected, actual.Speed);
            Assert.AreEqual(managedExpected, actual.Managed);
            Assert.AreEqual(macTableSizeExpected, actual.MACTableSize);
        }

        [TestMethod]
        public void ConstructorSwitchTest()
        {
            // Исходные данные
            string modelExpected = "SG200-08";
            string manufacturerExpected = "Cisco";
            decimal priceExpected = 200;
            int releaseYearExpected = 2022;
            int portCountExpected = 8;
            int speedExpected = 1000;
            bool managedExpected = true;
            string macTableSizeExpected = "8K";

            // Получение значения с помощью тестируемого метода
            Switch actual = new Switch(modelExpected, manufacturerExpected, priceExpected,
                releaseYearExpected, portCountExpected, speedExpected, managedExpected, macTableSizeExpected);

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(modelExpected, actual.Model);
            Assert.AreEqual(manufacturerExpected, actual.Manufacturer);
            Assert.AreEqual(priceExpected, actual.Price);
            Assert.AreEqual(releaseYearExpected, actual.ReleaseYear);
            Assert.AreEqual(portCountExpected, actual.PortCount);
            Assert.AreEqual(speedExpected, actual.Speed);
            Assert.AreEqual(managedExpected, actual.Managed);
            Assert.AreEqual(macTableSizeExpected, actual.MACTableSize);
        }

        [TestMethod]
        public void SetPortCountSwitchTest()
        {
            Switch actual = new Switch();

            // Исходные данные
            int expected = 16;

            // Получение значения с помощью тестируемого метода
            actual.PortCount = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.PortCount);
        }

        [TestMethod]
        public void SetSpeedTest()
        {
            Switch actual = new Switch();

            // Исходные данные
            int expected = 2500;

            // Получение значения с помощью тестируемого метода
            actual.Speed = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.Speed);
        }

        [TestMethod]
        public void SetManagedTest()
        {
            Switch actual = new Switch();

            // Исходные данные
            bool expected = true;

            // Получение значения с помощью тестируемого метода
            actual.Managed = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.Managed);
        }

        [TestMethod]
        public void SetMACTableSizeTest()
        {
            Switch actual = new Switch();

            // Исходные данные
            string expected = "16K";

            // Получение значения с помощью тестируемого метода
            actual.MACTableSize = expected;

            // Сравнение ожидаемого результата с полученным
            Assert.AreEqual(expected, actual.MACTableSize);
        }

    }
}