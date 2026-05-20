using System;

// ===== ЗАВДАННЯ 3: МІСТ =====

// Інтерфейс рендерингу
interface IRenderer
{
    void RenderCircle();
    void RenderSquare();
    void RenderTriangle();
}

// Векторний рендеринг
class VectorRenderer : IRenderer
{
    public void RenderCircle() =>
        Console.WriteLine("Drawing Circle as vectors");
    public void RenderSquare() =>
        Console.WriteLine("Drawing Square as vectors");
    public void RenderTriangle() =>
        Console.WriteLine("Drawing Triangle as vectors");
}

// Растровий рендеринг
class RasterRenderer : IRenderer
{
    public void RenderCircle() =>
        Console.WriteLine("Drawing Circle as pixels");
    public void RenderSquare() =>
        Console.WriteLine("Drawing Square as pixels");
    public void RenderTriangle() =>
        Console.WriteLine("Drawing Triangle as pixels");
}

// Базовий клас фігури
abstract class Shape
{
    protected IRenderer _renderer;

    public Shape(IRenderer renderer)
    {
        _renderer = renderer;
    }

    public abstract void Draw();
}

// Дочірні класи
class Circle : Shape
{
    public Circle(IRenderer renderer) : base(renderer) { }
    public override void Draw() => _renderer.RenderCircle();
}

class Square : Shape
{
    public Square(IRenderer renderer) : base(renderer) { }
    public override void Draw() => _renderer.RenderSquare();
}

class Triangle : Shape
{
    public Triangle(IRenderer renderer) : base(renderer) { }
    public override void Draw() => _renderer.RenderTriangle();
}

class Task3_Bridge
{
    public static void Run()
    {
        Console.WriteLine("\n===== Завдання 3: Міст =====\n");

        IRenderer vector = new VectorRenderer();
        IRenderer raster = new RasterRenderer();

        Shape[] shapes = {
            new Circle(vector),
            new Circle(raster),
            new Square(vector),
            new Square(raster),
            new Triangle(vector),
            new Triangle(raster)
        };

        foreach (var shape in shapes)
            shape.Draw();
    }
}