using System;
using System.Collections.Generic;
using System.Threading;

namespace DocumentRenderer
{
    // ============================================================
    // ПАТТЕРН 1: FLYWEIGHT
    // ============================================================

    class CharacterStyle
    {
        public string Font { get; }
        public int Size { get; }
        public string Color { get; }

        public CharacterStyle(string font, int size, string color)
        {
            Font = font; Size = size; Color = color;
        }

        public override string ToString() => $"[{Font}, {Size}pt, {Color}]";
    }

    class Character
    {
        private readonly CharacterStyle _sharedStyle;
        public char Symbol { get; }

        public Character(char symbol, CharacterStyle style)
        {
            Symbol = symbol; _sharedStyle = style;
        }

        public void Render(int x, int y)
        {
            Console.WriteLine($"  Символ '{Symbol}' @ ({x},{y}) со стилем {_sharedStyle}");
        }
    }

    class CharacterStyleFactory
    {
        private readonly Dictionary<string, CharacterStyle> _cache = new();

        public CharacterStyle GetStyle(string font, int size, string color)
        {
            string key = $"{font}_{size}_{color}";
            if (!_cache.ContainsKey(key))
            {
                _cache[key] = new CharacterStyle(font, size, color);
                Console.WriteLine($"  [Flyweight] Создан НОВЫЙ стиль: {key}");
            }
            else
            {
                Console.WriteLine($"  [Flyweight] ПЕРЕИСПОЛЬЗОВАН стиль: {key}");
            }
            return _cache[key];
        }

        public int CachedStylesCount => _cache.Count;
    }

    // ============================================================
    // ПАТТЕРН 2: PROXY
    // ============================================================

    interface IImage
    {
        string Filename { get; }
        void Render(int x, int y);
        int GetWidth();
        int GetHeight();
    }

    class HighResImage : IImage
    {
        private readonly int _width;
        private readonly int _height;
        private readonly byte[] _data;
        public string Filename { get; }

        public HighResImage(string filename)
        {
            Filename = filename;
            Console.WriteLine($"  [RealImage] Загрузка '{filename}' с диска...");
            Thread.Sleep(50);
            _width = 3840; _height = 2160;
            _data = new byte[_width * _height * 4];
            Console.WriteLine($"  [RealImage] '{filename}' загружено ({_data.Length / 1024} КБ)");
        }

        public void Render(int x, int y)
        {
            Console.WriteLine($"  [RealImage] Рендеринг '{Filename}' ({_width}x{_height}) @ ({x},{y})");
        }

        public int GetWidth() => _width;
        public int GetHeight() => _height;
    }

    class ImageProxy : IImage
    {
        private HighResImage? _realImage;
        public string Filename { get; }

        public ImageProxy(string filename)
        {
            Filename = filename;
            Console.WriteLine($"  [Proxy] Создан прокси для '{filename}' (загрузка отложена)");
        }

        private HighResImage GetReal()
        {
            if (_realImage == null)
            {
                Console.WriteLine($"  [Proxy] Первое обращение — загружаем реальный объект...");
                _realImage = new HighResImage(Filename);
            }
            return _realImage;
        }

        public void Render(int x, int y) => GetReal().Render(x, y);
        public int GetWidth() => GetReal().GetWidth();
        public int GetHeight() => GetReal().GetHeight();
    }

    // ============================================================
    // ПАТТЕРН 3: BRIDGE
    // ============================================================

    interface IRenderer
    {
        void RenderCircle(float radius, float x, float y);
        void RenderRectangle(float width, float height, float x, float y);
        void RenderLine(float x1, float y1, float x2, float y2);
    }

    class Raster2DRenderer : IRenderer
    {
        public void RenderCircle(float r, float x, float y) =>
            Console.WriteLine($"  [2D Raster] Круг: радиус={r}, центр=({x},{y})");
        public void RenderRectangle(float w, float h, float x, float y) =>
            Console.WriteLine($"  [2D Raster] Прямоугольник: {w}x{h} @ ({x},{y})");
        public void RenderLine(float x1, float y1, float x2, float y2) =>
            Console.WriteLine($"  [2D Raster] Линия: ({x1},{y1}) -> ({x2},{y2})");
    }

    class Renderer3D : IRenderer
    {
        public void RenderCircle(float r, float x, float y) =>
            Console.WriteLine($"  [3D] Сфера: радиус={r}, центр=({x},{y},0)");
        public void RenderRectangle(float w, float h, float x, float y) =>
            Console.WriteLine($"  [3D] Куб: {w}x{h}x{Math.Min(w,h)/2} @ ({x},{y},0)");
        public void RenderLine(float x1, float y1, float x2, float y2) =>
            Console.WriteLine($"  [3D] Линия: ({x1},{y1},0) -> ({x2},{y2},0)");
    }

    class VectorRenderer : IRenderer
    {
        public void RenderCircle(float r, float x, float y) =>
            Console.WriteLine($"  [SVG] <circle cx=\"{x}\" cy=\"{y}\" r=\"{r}\"/>");
        public void RenderRectangle(float w, float h, float x, float y) =>
            Console.WriteLine($"  [SVG] <rect x=\"{x}\" y=\"{y}\" width=\"{w}\" height=\"{h}\"/>");
        public void RenderLine(float x1, float y1, float x2, float y2) =>
            Console.WriteLine($"  [SVG] <line x1=\"{x1}\" y1=\"{y1}\" x2=\"{x2}\" y2=\"{y2}\"/>");
    }

    abstract class Shape
    {
        protected IRenderer Renderer;
        protected Shape(IRenderer renderer) { Renderer = renderer; }
        public abstract void Draw();
        public abstract string Name { get; }
    }

    class Circle : Shape
    {
        private readonly float _r, _x, _y;
        public Circle(float r, float x, float y, IRenderer renderer) : base(renderer)
        { _r = r; _x = x; _y = y; }
        public override string Name => "Круг";
        public override void Draw() => Renderer.RenderCircle(_r, _x, _y);
    }

    class Rectangle : Shape
    {
        private readonly float _w, _h, _x, _y;
        public Rectangle(float w, float h, float x, float y, IRenderer renderer) : base(renderer)
        { _w = w; _h = h; _x = x; _y = y; }
        public override string Name => "Прямоугольник";
        public override void Draw() => Renderer.RenderRectangle(_w, _h, _x, _y);
    }

    class Line : Shape
    {
        private readonly float _x1, _y1, _x2, _y2;
        public Line(float x1, float y1, float x2, float y2, IRenderer renderer) : base(renderer)
        { _x1 = x1; _y1 = y1; _x2 = x2; _y2 = y2; }
        public override string Name => "Линия";
        public override void Draw() => Renderer.RenderLine(_x1, _y1, _x2, _y2);
    }

    // ============================================================
    // ПАТТЕРН 4: DECORATOR
    // ============================================================

    interface IGraphicComponent
    {
        void Render();
        string GetDescription();
    }

    class SimpleGraphic : IGraphicComponent
    {
        private readonly string _name;
        public SimpleGraphic(string name) { _name = name; }
        public void Render() => Console.WriteLine($"  [Graphic] Рендеринг: {_name}");
        public string GetDescription() => _name;
    }

    abstract class GraphicDecorator : IGraphicComponent
    {
        protected readonly IGraphicComponent _component;
        protected GraphicDecorator(IGraphicComponent component) { _component = component; }
        public virtual void Render() => _component.Render();
        public virtual string GetDescription() => _component.GetDescription();
    }

    class BorderDecorator : GraphicDecorator
    {
        private readonly int _thickness;
        private readonly string _color;
        public BorderDecorator(IGraphicComponent c, int thickness = 2, string color = "Black")
            : base(c) { _thickness = thickness; _color = color; }
        public override void Render()
        {
            _component.Render();
            Console.WriteLine($"  [Decorator] + Рамка: толщина={_thickness}px, цвет={_color}");
        }
        public override string GetDescription() =>
            _component.GetDescription() + $" + Рамка({_color},{_thickness}px)";
    }

    class ShadowDecorator : GraphicDecorator
    {
        private readonly int _ox, _oy, _blur;
        public ShadowDecorator(IGraphicComponent c, int ox = 5, int oy = 5, int blur = 10)
            : base(c) { _ox = ox; _oy = oy; _blur = blur; }
        public override void Render()
        {
            _component.Render();
            Console.WriteLine($"  [Decorator] + Тень: смещение=({_ox},{_oy}), размытие={_blur}px");
        }
        public override string GetDescription() =>
            _component.GetDescription() + $" + Тень(offset={_ox},{_oy})";
    }

    class OpacityDecorator : GraphicDecorator
    {
        private readonly float _opacity;
        public OpacityDecorator(IGraphicComponent c, float opacity = 0.8f)
            : base(c) { _opacity = Math.Clamp(opacity, 0f, 1f); }
        public override void Render()
        {
            _component.Render();
            Console.WriteLine($"  [Decorator] + Прозрачность: {_opacity * 100:F0}%");
        }
        public override string GetDescription() =>
            _component.GetDescription() + $" + Прозрачность({_opacity * 100:F0}%)";
    }

    // ============================================================
    // ТОЧКА ВХОДА
    // ============================================================

    class Program
    {
        static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 60));
            Console.WriteLine($"  {title}");
            Console.WriteLine(new string('=', 60));
        }

        static void PrintSub(string title) => Console.WriteLine($"\n  -- {title} --");

        static void Main(string[] args)
        {
            Console.WriteLine("***********************************************************");
            Console.WriteLine("*      СИСТЕМА РЕНДЕРИНГА ДОКУМЕНТОВ                     *");
            Console.WriteLine("*  Паттерны: Flyweight, Proxy, Bridge, Decorator         *");
            Console.WriteLine("***********************************************************");

            // --- FLYWEIGHT ---
            PrintHeader("ПАТТЕРН 1: FLYWEIGHT -- Стили символов");
            Console.WriteLine("  6 символов, только 2 уникальных стиля\n");

            var factory = new CharacterStyleFactory();
            var chars = new (char sym, string font, int size, string color, int x, int y)[]
            {
                ('H', "Arial", 12, "Black", 0,  0),
                ('e', "Arial", 12, "Black", 10, 0),
                ('l', "Arial", 12, "Black", 20, 0),
                ('l', "Arial", 12, "Black", 30, 0),
                ('o', "Arial", 12, "Black", 40, 0),
                ('!', "Times", 14, "Red",   50, 0),
            };

            foreach (var (sym, font, size, color, x, y) in chars)
                new Character(sym, factory.GetStyle(font, size, color)).Render(x, y);

            Console.WriteLine($"\n  Итог: {chars.Length} символов, {factory.CachedStylesCount} объектов стилей в памяти");

            // --- PROXY ---
            PrintHeader("ПАТТЕРН 2: PROXY -- Ленивая загрузка изображений");

            PrintSub("Создание прокси (изображения НЕ грузятся)");
            IImage img1 = new ImageProxy("photo_4K.png");
            IImage img2 = new ImageProxy("background_8K.jpg");
            IImage img3 = new ImageProxy("logo_hires.png");

            PrintSub("Первое обращение к img1 (загрузка происходит здесь)");
            img1.Render(100, 200);

            PrintSub("Повторное обращение к img1 (используется кэш)");
            img1.Render(150, 250);

            PrintSub("img3 не потребовался -- реальный объект не создан");
            Console.WriteLine($"  Прокси '{img3.Filename}' существует, но данные не загружены.");

            // --- BRIDGE ---
            PrintHeader("ПАТТЕРН 3: BRIDGE -- Фигуры x Рендереры");

            var renderers = new (IRenderer r, string name)[]
            {
                (new Raster2DRenderer(), "2D Raster"),
                (new Renderer3D(),       "3D"),
                (new VectorRenderer(),   "Vector/SVG"),
            };

            foreach (var (renderer, rName) in renderers)
            {
                PrintSub($"Рендерер: {rName}");
                Shape[] shapes =
                {
                    new Circle(50, 100, 100, renderer),
                    new Rectangle(200, 100, 50, 50, renderer),
                    new Line(0, 0, 300, 300, renderer),
                };
                foreach (var s in shapes)
                {
                    Console.Write($"  {s.Name}: ");
                    s.Draw();
                }
            }

            // --- DECORATOR ---
            PrintHeader("ПАТТЕРН 4: DECORATOR -- Динамические эффекты");

            PrintSub("Базовый компонент");
            IGraphicComponent logo = new SimpleGraphic("Логотип компании");
            logo.Render();
            Console.WriteLine($"  Описание: {logo.GetDescription()}");

            PrintSub("Добавляем рамку");
            IGraphicComponent withBorder = new BorderDecorator(logo, thickness: 3, color: "Blue");
            withBorder.Render();
            Console.WriteLine($"  Описание: {withBorder.GetDescription()}");

            PrintSub("Добавляем тень поверх рамки");
            IGraphicComponent withShadow = new ShadowDecorator(withBorder, ox: 8, oy: 8, blur: 15);
            withShadow.Render();
            Console.WriteLine($"  Описание: {withShadow.GetDescription()}");

            PrintSub("Все три эффекта: рамка + тень + прозрачность");
            IGraphicComponent full = new OpacityDecorator(withShadow, opacity: 0.75f);
            full.Render();
            Console.WriteLine($"  Описание: {full.GetDescription()}");

            PrintSub("Другой объект: прозрачность + рамка");
            IGraphicComponent chart = new SimpleGraphic("Диаграмма продаж");
            IGraphicComponent chartDec = new BorderDecorator(
                new OpacityDecorator(chart, 0.9f), thickness: 1, color: "Gray");
            chartDec.Render();
            Console.WriteLine($"  Описание: {chartDec.GetDescription()}");

            // --- ИТОГ ---
            PrintHeader("ИТОГ");
            Console.WriteLine("  Flyweight  -- 6 символов используют 2 объекта стиля (не 6)");
            Console.WriteLine("  Proxy      -- тяжёлое изображение загружено только при обращении");
            Console.WriteLine("  Bridge     -- 3 фигуры x 3 рендерера без комбинаторного взрыва");
            Console.WriteLine("  Decorator  -- цепочка из 3 эффектов без изменения базового кода");
            Console.WriteLine();
        }
    }
}
