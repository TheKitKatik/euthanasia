namespace euthanasia.third_lab.stage_1;

using System;
using System.Collections.Generic;

interface IShape
{
    void Draw();
}

abstract class Shape : IShape
{
    private readonly string _color;

    protected string Color => _color;

    protected Shape(string color)
    {
        if (string.IsNullOrWhiteSpace(color))
            throw new ArgumentException("Цвет не может быть пустым", nameof(color));
        _color = color;
    }

    public abstract void Draw();
}

class Circle : Shape
{
    public Circle(string color) : base(color) { }

    public override void Draw() =>
        Console.WriteLine($"[{Color}] Круг       ●");
}

class Square : Shape
{
    public Square(string color) : base(color) { }

    public override void Draw() =>
        Console.WriteLine($"[{Color}] Квадрат    ■");
}

class Triangle : Shape
{
    public Triangle(string color) : base(color) { }

    public override void Draw() =>
        Console.WriteLine($"[{Color}] Треугольник ▲");
}

interface IShapeCreator
{
    IShape Create(string color);
}


abstract class ShapeCreator : IShapeCreator
{
    protected abstract Shape CreateShape(string color);

    public IShape Create(string color)
    {
        Shape shape = CreateShape(color);
        Console.WriteLine($"Создана фигура: {shape.GetType().Name}, цвет={color}");
        return shape;
    }
}

class CircleCreator : ShapeCreator
{
    protected override Shape CreateShape(string color) => new Circle(color);
}

class SquareCreator : ShapeCreator
{
    protected override Shape CreateShape(string color) => new Square(color);
}

class TriangleCreator : ShapeCreator
{
    protected override Shape CreateShape(string color) => new Triangle(color);
}

class Program
{
    private static readonly string[] Colors = { "Красный", "Синий", "Зелёный" };

    private static List<IShape> CreateShapesWithColor(string color)
    {
        var creators = new List<IShapeCreator>
        {
            new CircleCreator(),
            new SquareCreator(),
            new TriangleCreator()
        };

        var shapes = new List<IShape>();
        foreach (var creator in creators)
            shapes.Add(creator.Create(color));

        return shapes;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Этап 1: Фабричный метод ===\n");

        while (true)
        {
            Console.WriteLine("Выберите цвет фигур:");
            for (int i = 0; i < Colors.Length; i++)
                Console.WriteLine($"  {i + 1}. {Colors[i]}");
            Console.WriteLine("  0. Выход");
            Console.Write("> ");

            string? input = Console.ReadLine();
            if (input == "0") break;

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= Colors.Length)
            {
                string color = Colors[choice - 1];
                Console.WriteLine($"\n--- Создаём фигуры ({color}) ---");
                List<IShape> shapes = CreateShapesWithColor(color);

                Console.WriteLine("\n--- Рисуем фигуры ---");
                foreach (IShape shape in shapes)
                    shape.Draw();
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
