namespace euthanasia.fourth_lab;

using System;
using System.Collections.Generic;
using System.Threading;

// ============================================================
//  МОДЕЛЬ: класс Computer
// ============================================================

/// <summary>
/// Класс, описывающий конфигурацию компьютера.
/// Реализует интерфейс ICloneable для поддержки паттерна Prototype.
/// </summary>
class Computer : ICloneable
{
    public string Processor       { get; set; } = string.Empty;
    public int    RamGb           { get; set; }
    public string VideoCard       { get; set; } = string.Empty;
    public List<string> Extras    { get; set; } = new List<string>();

    // ---- Prototype: поверхностное копирование ----
    /// <summary>
    /// Поверхностное копирование: список Extras — та же ссылка!
    /// Изменение элементов в клоне затронет оригинал.
    /// </summary>
    public object Clone()
    {
        return this.MemberwiseClone();   // копирует поля, но НЕ копирует содержимое списка
    }

    // ---- Prototype: глубокое копирование ----
    /// <summary>
    /// Глубокое копирование: создаётся новый список Extras с теми же строками.
    /// Изменение клонированного списка не затронет оригинал.
    /// </summary>
    public Computer DeepClone()
    {
        return new Computer
        {
            Processor = this.Processor,
            RamGb     = this.RamGb,
            VideoCard = this.VideoCard,
            Extras    = new List<string>(this.Extras)   // новый список
        };
    }

    public override string ToString()
    {
        string extras = Extras.Count > 0
            ? string.Join(", ", Extras)
            : "нет";
        return $"  Процессор : {Processor}\n" +
               $"  ОЗУ       : {RamGb} ГБ\n" +
               $"  Видеокарта: {VideoCard}\n" +
               $"  Доп. ком. : {extras}";
    }
}

// ============================================================
//  ПАТТЕРН BUILDER: строитель компьютера
// ============================================================

/// <summary>
/// Интерфейс строителя — объявляет шаги сборки.
/// </summary>
interface IComputerBuilder
{
    IComputerBuilder SetProcessor(string cpu);
    IComputerBuilder SetRam(int gb);
    IComputerBuilder SetVideoCard(string gpu);
    IComputerBuilder AddExtra(string component);
    Computer Build();
}

/// <summary>
/// Конкретный строитель.
/// </summary>
class ComputerBuilder : IComputerBuilder
{
    private Computer _computer = new Computer();

    // Сброс строителя — позволяет переиспользовать тот же Builder
    public ComputerBuilder Reset() { _computer = new Computer(); return this; }

    public IComputerBuilder SetProcessor(string cpu) { _computer.Processor = cpu; return this; }
    public IComputerBuilder SetRam(int gb)            { _computer.RamGb     = gb;  return this; }
    public IComputerBuilder SetVideoCard(string gpu)  { _computer.VideoCard = gpu; return this; }
    public IComputerBuilder AddExtra(string component){ _computer.Extras.Add(component); return this; }

    public Computer Build()
    {
        Computer result = _computer;
        Reset();        // готовим Builder к следующему использованию
        return result;
    }
}

// ============================================================
//  ПАТТЕРН FACTORY METHOD: фабричный метод конфигураций
// ============================================================

/// <summary>
/// Абстрактная фабрика-директор: знает, как собрать определённый тип ПК.
/// </summary>
abstract class PcFactory
{
    protected readonly ComputerBuilder Builder = new ComputerBuilder();

    /// <summary>Фабричный метод — создаёт конкретную конфигурацию.</summary>
    public abstract Computer Create();
}

class OfficePcFactory : PcFactory
{
    public override Computer Create() =>
        Builder
            .SetProcessor("Intel Core i3-12100")
            .SetRam(8)
            .SetVideoCard("Intel UHD Graphics 730 (встроенная)")
            .AddExtra("SSD 256 ГБ")
            .AddExtra("Wi-Fi адаптер")
            .Build();
}

class GamingPcFactory : PcFactory
{
    public override Computer Create() =>
        Builder
            .SetProcessor("AMD Ryzen 7 7700X")
            .SetRam(32)
            .SetVideoCard("NVIDIA GeForce RTX 4070")
            .AddExtra("SSD NVMe 1 ТБ")
            .AddExtra("Жидкостное охлаждение")
            .AddExtra("RGB подсветка")
            .Build();
}

class HomePcFactory : PcFactory
{
    public override Computer Create() =>
        Builder
            .SetProcessor("Intel Core i5-12400")
            .SetRam(16)
            .SetVideoCard("NVIDIA GeForce GTX 1660 Super")
            .AddExtra("SSD 512 ГБ")
            .AddExtra("HDD 2 ТБ")
            .AddExtra("Кард-ридер")
            .Build();
}

// ============================================================
//  ПАТТЕРН SINGLETON: реестр прототипов (потокобезопасный)
// ============================================================

/// <summary>
/// Реестр прототипов — хранит предопределённые конфигурации.
/// Реализован как потокобезопасный Singleton (double-checked locking).
/// </summary>
class PrototypeRegistry
{
    // ----- Singleton -----
    private static PrototypeRegistry? _instance;
    private static readonly object _lock = new object();

    /// <summary>
    /// Потокобезопасное получение единственного экземпляра (double-checked locking).
    /// </summary>
    public static PrototypeRegistry Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new PrototypeRegistry();
                }
            }
            return _instance;
        }
    }

    // Приватный конструктор — запрещает создание извне
    private PrototypeRegistry()
    {
        // Заполняем реестр предопределёнными конфигурациями
        _prototypes["office"] = new OfficePcFactory().Create();
        _prototypes["gaming"] = new GamingPcFactory().Create();
        _prototypes["home"]   = new HomePcFactory().Create();
    }

    // ----- Хранилище прототипов -----
    private readonly Dictionary<string, Computer> _prototypes =
        new Dictionary<string, Computer>();

    /// <summary>Регистрирует новый прототип под заданным ключом.</summary>
    public void Register(string key, Computer prototype) =>
        _prototypes[key] = prototype;

    /// <summary>Удаляет прототип из реестра.</summary>
    public void Unregister(string key) =>
        _prototypes.Remove(key);

    /// <summary>Возвращает глубокую копию прототипа по ключу.</summary>
    public Computer? GetDeepClone(string key) =>
        _prototypes.TryGetValue(key, out var proto) ? proto.DeepClone() : null;

    /// <summary>Возвращает поверхностную копию прототипа по ключу.</summary>
    public Computer? GetShallowClone(string key) =>
        _prototypes.TryGetValue(key, out var proto) ? (Computer)proto.Clone() : null;

    /// <summary>Список зарегистрированных ключей.</summary>
    public IEnumerable<string> Keys => _prototypes.Keys;
}

// ============================================================
//  ТОЧКА ВХОДА: демонстрация всех паттернов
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

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // --------------------------------------------------
        // 1. BUILDER + FACTORY METHOD
        // --------------------------------------------------
        PrintHeader("1. Паттерн Builder + Factory Method");

        PcFactory[] factories =
        {
            new OfficePcFactory(),
            new GamingPcFactory(),
            new HomePcFactory()
        };
        string[] names = { "Офисный ПК", "Игровой ПК", "Домашний ПК" };

        for (int i = 0; i < factories.Length; i++)
        {
            Computer pc = factories[i].Create();
            Console.WriteLine($"\n[ {names[i]} ]");
            Console.WriteLine(pc);
        }

        // --------------------------------------------------
        // 2. SINGLETON: проверяем единственность экземпляра
        // --------------------------------------------------
        PrintHeader("2. Паттерн Singleton — реестр прототипов");

        var reg1 = PrototypeRegistry.Instance;
        var reg2 = PrototypeRegistry.Instance;
        Console.WriteLine($"reg1 == reg2 (один и тот же экземпляр): {ReferenceEquals(reg1, reg2)}");
        Console.WriteLine($"Зарегистрированные прототипы: {string.Join(", ", reg1.Keys)}");

        // Многопоточная проверка: все потоки получат один и тот же экземпляр
        Console.WriteLine("\nМногопоточная проверка (5 потоков):");
        var instances = new PrototypeRegistry[5];
        var threads = new Thread[5];
        for (int i = 0; i < 5; i++)
        {
            int idx = i;
            threads[idx] = new Thread(() => instances[idx] = PrototypeRegistry.Instance);
            threads[idx].Start();
        }
        foreach (var t in threads) t.Join();

        bool allSame = true;
        for (int i = 1; i < instances.Length; i++)
            if (!ReferenceEquals(instances[0], instances[i])) { allSame = false; break; }
        Console.WriteLine($"Все потоки получили один экземпляр: {allSame}");

        // --------------------------------------------------
        // 3. PROTOTYPE: глубокое и поверхностное копирование
        // --------------------------------------------------
        PrintHeader("3. Паттерн Prototype — клонирование конфигураций");

        var registry = PrototypeRegistry.Instance;

        // --- Глубокое копирование ---
        Console.WriteLine("\n--- Глубокое копирование (gaming) ---");
        Computer original = registry.GetDeepClone("gaming")!;
        Computer deepClone = original.DeepClone();

        Console.WriteLine($"original.Extras == deepClone.Extras (ссылки): " +
                          $"{ReferenceEquals(original.Extras, deepClone.Extras)}");

        deepClone.Processor = "Intel Core i9-13900K";
        deepClone.Extras.Add("Контроллер подсветки");

        Console.WriteLine("\nОригинал после изменения клона:");
        Console.WriteLine(original);
        Console.WriteLine("\nГлубокий клон (изменён):");
        Console.WriteLine(deepClone);

        // --- Поверхностное копирование ---
        Console.WriteLine("\n--- Поверхностное копирование (gaming) ---");
        Computer source      = registry.GetDeepClone("gaming")!;
        Computer shallowCopy = (Computer)source.Clone();

        Console.WriteLine($"source.Extras == shallowCopy.Extras (ссылки): " +
                          $"{ReferenceEquals(source.Extras, shallowCopy.Extras)}");

        shallowCopy.Processor = "Intel Core i9-13900K";   // не влияет на оригинал
        shallowCopy.Extras.Add("ЭКСТРА ОТ КЛОНА");        // !!! влияет на оригинал!

        Console.WriteLine("\nИсточник ПОСЛЕ изменения поверхностной копии:");
        Console.WriteLine(source);
        Console.WriteLine("\nПоверхностная копия (изменена):");
        Console.WriteLine(shallowCopy);
        Console.WriteLine("\n>>> Видно: строка 'ЭКСТРА ОТ КЛОНА' появилась в ОБОИХ объектах,");
        Console.WriteLine("    т.к. список Extras — общая ссылка при shallow copy.");

        // --------------------------------------------------
        // 4. РЕГИСТРАЦИЯ СОБСТВЕННОГО ПРОТОТИПА
        // --------------------------------------------------
        PrintHeader("4. Регистрация пользовательского прототипа в реестре");

        Computer customPc = new ComputerBuilder()
            .SetProcessor("AMD Ryzen 5 5600G")
            .SetRam(16)
            .SetVideoCard("AMD Radeon RX 6600")
            .AddExtra("SSD 512 ГБ")
            .AddExtra("ТВ-тюнер")
            .Build();

        registry.Register("custom_media", customPc);
        Console.WriteLine($"Прототипы после регистрации: {string.Join(", ", registry.Keys)}");

        Computer mediaClone = registry.GetDeepClone("custom_media")!;
        Console.WriteLine("\nКлон пользовательского прототипа 'custom_media':");
        Console.WriteLine(mediaClone);

        // --------------------------------------------------
        // Итог
        // --------------------------------------------------
        PrintHeader("Демонстрация завершена");
        Console.WriteLine("\nРеализованные паттерны:");
        Console.WriteLine("  Builder        — пошаговое конструирование конфигураций");
        Console.WriteLine("  Factory Method — OfficePcFactory / GamingPcFactory / HomePcFactory");
        Console.WriteLine("  Prototype      — Clone() (shallow) и DeepClone() (deep)");
        Console.WriteLine("  Singleton      — PrototypeRegistry (double-checked locking)");
        Console.WriteLine();
    }
}