using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        // Задание 1
        TestPlay();

        // Задание 2
        TestShop();

        // Задание 3
        TestPlayAndShop();

        // Задание 4
        MemoryAllocator allocator = new MemoryAllocator();
        allocator.RunTest();
    }

    static void TestPlay()
    {
        Console.WriteLine("\nЗадание 1");

        Play p = new Play("Гамлет", "Шекспир", "Драма", 1600);
        p = null;

        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    static void TestShop()
    {
        Console.WriteLine("\nЗадание 2");

        using (Shop shop = new Shop("АТБ", "Одесса", ShopType.Food))
        {
            Console.WriteLine(shop);
        }

        Shop shop2 = new Shop("Zara", "Киев", ShopType.Clothes);
        shop2.Dispose();
    }

    static void TestPlayAndShop()
    {
        Console.WriteLine("\nЗадание 3");

        Play p = new Play("Ревизор", "Гоголь", "Комедия", 1836);
        p.Dispose();

        Shop s = new Shop("Epicentr", "Львов", ShopType.Household);
        s = null;

        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
}

// Задание 1
class Play
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }

    public Play(string title, string author, string genre, int year)
    {
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;

        Console.WriteLine("Создана пьеса: " + Title);
    }

    ~Play()
    {
        Console.WriteLine("Деструктор пьесы: " + Title);
    }

    public void Dispose()
    {
        Console.WriteLine("Dispose пьесы: " + Title);
    }

    public override string ToString()
    {
        return $"{Title} | {Author} | {Genre} | {Year}";
    }
}

// Задание 2
enum ShopType
{
    Food,
    Household,
    Clothes,
    Shoes
}

class Shop : IDisposable
{
    public string Name { get; set; }
    public string Address { get; set; }
    public ShopType Type { get; set; }

    public Shop(string name, string address, ShopType type)
    {
        Name = name;
        Address = address;
        Type = type;

        Console.WriteLine("Создан магазин: " + Name);
    }

    public void Dispose()
    {
        Console.WriteLine("Dispose магазина: " + Name);
    }

    ~Shop()
    {
        Console.WriteLine("Деструктор магазина: " + Name);
    }

    public override string ToString()
    {
        return $"{Name} | {Address} | {Type}";
    }
}

//  Задание 4 
class MemoryAllocator : IDisposable
{
    private string[] data;

    public void RunTest()
    {
        Console.WriteLine("\nЗадание 4");

        Stopwatch sw = new Stopwatch();

        sw.Start();

        data = new string[1_000_000];

        for (int i = 0; i < data.Length; i++)
        {
            data[i] = "Item " + i;
        }

        Console.WriteLine("Создано объектов: 1 000 000");

        Console.WriteLine("Поколение массива: " + GC.GetGeneration(data));

        GC.Collect();

        Console.WriteLine("После GC поколение: " + GC.GetGeneration(data));

        sw.Stop();

        Console.WriteLine("Время: " + sw.ElapsedMilliseconds + " ms");

        Dispose();
    }

    public void Dispose()
    {
        data = null;
        Console.WriteLine("MemoryAllocator Dispose вызван");
    }

    ~MemoryAllocator()
    {
        Console.WriteLine("MemoryAllocator destructor вызван");
    }
}