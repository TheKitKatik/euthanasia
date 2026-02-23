namespace euthanasia.third_lab.stage_2;

using System;
using System.Collections.Generic;

interface ICircle
{
    void Draw();
}

interface ISquare
{
    void Draw();
}

interface ITriangle
{
    void Draw();
}

abstract class Shape
{
    private readonly string _color;

    protected string Color => _color;

    protected Shape(string color)
    {
        if (string.IsNullOrWhiteSpace(color))
            throw new ArgumentException("Цвет не может быть пустым", nameof(color));
        _color = color;
    }
}

class RedCircle : Shape, ICircle
{
    public RedCircle() : base("Красный") { }
    public void Draw() => Console.WriteLine($"[{Color}] Круг       ●");
}

class RedSquare : Shape, ISquare
{
    public RedSquare() : base("Красный") { }
    public void Draw() => Console.WriteLine($"[{Color}] Квадрат    ■");
}

class RedTriangle : Shape, ITriangle
{
    public RedTriangle() : base("Красный") { }
    public void Draw() => Console.WriteLine($"[{Color}] Треугольник ▲");
}

class BlueCircle : Shape, ICircle
{
    public BlueCircle() : base("Синий") { }
    public void Draw() => Console.WriteLine($"[{Color}] Круг       ●");
}

class BlueSquare : Shape, ISquare
{
    public BlueSquare() : base("Синий") { }
    public void Draw() => Console.WriteLine($"[{Color}] Квадрат    ■");
}

class BlueTriangle : Shape, ITriangle
{
    public BlueTriangle() : base("Синий") { }
    public void Draw() => Console.WriteLine($"[{Color}] Треугольник ▲");
}

class GreenCircle : Shape, ICircle
{
    public GreenCircle() : base("Зелёный") { }
    public void Draw() => Console.WriteLine($"[{Color}] Круг       ●");
}

class GreenSquare : Shape, ISquare
{
    public GreenSquare() : base("Зелёный") { }
    public void Draw() => Console.WriteLine($"[{Color}] Квадрат    ■");
}

class GreenTriangle : Shape, ITriangle
{
    public GreenTriangle() : base("Зелёный") { }
    public void Draw() => Console.WriteLine($"[{Color}] Треугольник ▲");
}

interface IShapeFactory
{
    ICircle   CreateCircle();
    ISquare   CreateSquare();
    ITriangle CreateTriangle();
}

class RedShapeFactory : IShapeFactory
{
    public ICircle   CreateCircle()   => new RedCircle();
    public ISquare   CreateSquare()   => new RedSquare();
    public ITriangle CreateTriangle() => new RedTriangle();
}

class BlueShapeFactory : IShapeFactory
{
    public ICircle   CreateCircle()   => new BlueCircle();
    public ISquare   CreateSquare()   => new BlueSquare();
    public ITriangle CreateTriangle() => new BlueTriangle();
}

class GreenShapeFactory : IShapeFactory
{
    public ICircle   CreateCircle()   => new GreenCircle();
    public ISquare   CreateSquare()   => new GreenSquare();
    public ITriangle CreateTriangle() => new GreenTriangle();
}

class ShapeRenderer
{
    private readonly IShapeFactory _factory;

    public ShapeRenderer(IShapeFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public void RenderAll()
    {
        ICircle   circle   = _factory.CreateCircle();
        ISquare   square   = _factory.CreateSquare();
        ITriangle triangle = _factory.CreateTriangle();

        circle.Draw();
        square.Draw();
        triangle.Draw();
    }
}

class Program
{
    private static readonly Dictionary<string, IShapeFactory> Factories =
        new Dictionary<string, IShapeFactory>
        {
            { "1", new RedShapeFactory()   },
            { "2", new BlueShapeFactory()  },
            { "3", new GreenShapeFactory() }
        };

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Этап 2: Абстрактная фабрика ===\n");

        while (true)
        {
            Console.WriteLine("Выберите цвет фигур:");
            Console.WriteLine("  1. Красный");
            Console.WriteLine("  2. Синий");
            Console.WriteLine("  3. Зелёный");
            Console.WriteLine("  0. Выход");
            Console.Write("> ");

            string? input = Console.ReadLine();
            if (input == "0") break;

            if (input != null && Factories.TryGetValue(input, out IShapeFactory? factory))
            {
                Console.WriteLine();
                ShapeRenderer renderer = new ShapeRenderer(factory);
                renderer.RenderAll();
            }
            else
            {
                Console.WriteLine("Неверный ввод, попробуйте снова.");
            }

            Console.WriteLine();
        }

        Console.WriteLine("До свидания!");
    }
}