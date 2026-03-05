using FileSystemLab.Adapter;
using FileSystemLab.Composite;
using FileSystemLab.Facade;

namespace FileSystemLab
{
    class Program
    {
        static void Main(string[] args)
        {
            PrintHeader();

            DemoComposite();
            
            DemoAdapter();
            
            DemoFacade();

            PrintFooter();
        }
        
        static void DemoComposite()
        {
            PrintDemoHeader("COMPOSITE: Иерархическая структура файлов и папок");

            // 1. Строим дерево вручную
            Console.WriteLine("▶ 1. Построение дерева:");

            var root = new FolderComposite("MyProject", "");

            var src = new FolderComposite("src", root.Path);
            var tests = new FolderComposite("tests", root.Path);
            var docs = new FolderComposite("docs", root.Path);

            var mainCs = new FileLeaf("Program.cs", src.Path, 4096, "using System;\nclass Program { static void Main() { } }");
            var adapterCs = new FileLeaf("Adapter.cs", src.Path, 2048, "namespace App { class Adapter { } }");
            var compositeCs = new FileLeaf("Composite.cs", src.Path, 3072, "namespace App { class Composite { } }");

            var testCs = new FileLeaf("UnitTests.cs", tests.Path, 1536, "[TestClass] public class Tests { }");
            var readmeMd = new FileLeaf("README.md", docs.Path, 512, "# MyProject\nАрхитектурные паттерны на C#");
            var gitignore = new FileLeaf(".gitignore", root.Path, 128, "bin/\nobj/\n*.user");

            src.Add(mainCs);
            src.Add(adapterCs);
            src.Add(compositeCs);
            tests.Add(testCs);
            docs.Add(readmeMd);
            root.Add(src);
            root.Add(tests);
            root.Add(docs);
            root.Add(gitignore);

            Console.WriteLine();

            // 2. Отображение дерева
            Console.WriteLine("▶ 2. Визуализация дерева (рекурсивный Display):");
            root.Display();

            // 3. Рекурсивный подсчёт размера
            Console.WriteLine();
            Console.WriteLine("▶ 3. Рекурсивный подсчёт размеров:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"   Размер src/:    {src.GetSize(),8} байт");
            Console.WriteLine($"   Размер tests/:  {tests.GetSize(),8} байт");
            Console.WriteLine($"   Размер docs/:   {docs.GetSize(),8} байт");
            Console.WriteLine($"   Размер root/:   {root.GetSize(),8} байт  (сумма всех)");
            Console.ResetColor();

            // 4. Поиск элемента
            Console.WriteLine();
            Console.WriteLine("▶ 4. Поиск элемента по имени:");
            var found = root.Find("Adapter.cs");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"   Find(\"Adapter.cs\") → {found}");
            Console.ResetColor();

            // 5. Копирование папки
            Console.WriteLine();
            Console.WriteLine("▶ 5. Копирование папки src/ в backup/:");
            var backup = new FolderComposite("backup", "");
            src.Copy(backup);
            Console.WriteLine();
            backup.Display();

            // 6. Удаление
            Console.WriteLine();
            Console.WriteLine("▶ 6. Рекурсивное удаление tests/:");
            tests.Delete();

            // 7. Состояние после удаления
            Console.WriteLine();
            Console.WriteLine("▶ 7. Дерево после удаления (src осталась, tests удалена):");
            Console.WriteLine("   (tests/ удалена из ФС, но root всё ещё содержит ссылку — демо)");
            src.Display();

            // 8. Статистика через Visitor
            Console.WriteLine();
            Console.WriteLine("▶ 8. Статистика через Visitor:");
            var (files, folders) = root.CountItems();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"   Всего файлов:  {files}");
            Console.WriteLine($"   Всего папок:   {folders}");
            Console.ResetColor();
        }

        // ════════════════════════════════════════════════════════════════
        static void DemoAdapter()
        {
            PrintDemoHeader("ADAPTER: Единый интерфейс для разных файловых систем");

            // Создаём адаптеры — единый интерфейс, разные реализации
            IFileSystemAdapter localFs = new LocalFileSystemAdapter();
            IFileSystemAdapter cloudFs = new CloudStorageAdapter("lab-bucket");

            // Работаем с обоими через ОДИНАКОВЫЙ интерфейс IFileSystemAdapter
            foreach (var adapter in new[] { localFs, cloudFs })
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  📂 Файловая система: {adapter.SystemName}");
                Console.ResetColor();

                // ListContents — через адаптер, не зная деталей реализации
                string rootPath = adapter == localFs ? "/home/user" : "/";
                Console.WriteLine($"  Содержимое пути '{rootPath}':");
                foreach (var entry in adapter.ListContents(rootPath))
                {
                    Console.ForegroundColor = entry.IsDirectory ? ConsoleColor.Yellow : ConsoleColor.White;
                    Console.WriteLine($"    {entry}");
                    Console.ResetColor();
                }

                // WriteFile и ReadFile
                string testPath = adapter == localFs
                    ? "/home/user/documents/test_adapter.txt"
                    : "/test/adapter_check.txt";

                string testContent = $"Записано через {adapter.SystemName} в {DateTime.Now:HH:mm:ss}";
                adapter.WriteFile(testPath, testContent);

                string readBack = adapter.ReadFile(testPath);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n  Запись/чтение через адаптер:");
                Console.WriteLine($"    Записали: \"{testContent[..Math.Min(50, testContent.Length)]}...\"");
                Console.WriteLine($"    Прочли:   \"{readBack[..Math.Min(50, readBack.Length)]}...\"");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("  ✅ Оба адаптера используют ОДИНАКОВЫЙ интерфейс IFileSystemAdapter.");
            Console.WriteLine("     Клиентский код не знает, с чем работает: Local или Cloud!");
            Console.ResetColor();
        }

        // ════════════════════════════════════════════════════════════════
        static void DemoFacade()
        {
            PrintDemoHeader("FACADE: Высокоуровневые сценарии");

            var local = new LocalFileSystemAdapter();
            var cloud = new CloudStorageAdapter("production-backup");
            var facade = new FileSystemFacade(local, cloud);

            // Сценарий A: Синхронизация локальной папки в облако
            Console.WriteLine("▶ A. Синхронизация локальной папки → облако");
            facade.SynchronizeToCloud("/home/user/documents", "/sync/documents");

            // Сценарий B: Создание резервной копии
            Console.WriteLine("\n▶ B. Создание резервной копии");
            facade.CreateBackup("/home/user", "v1.0-release");

            // Сценарий C: Построение дерева из адаптера
            Console.WriteLine("\n▶ C. Построение Composite-дерева из облачной ФС");
            var cloudTree = facade.BuildTreeFromAdapter(cloud, "/backups", "cloud-root");
            cloudTree.Display();

            // Сценарий D: Поиск дубликатов
            Console.WriteLine("\n▶ D. Поиск дубликатов в Composite-дереве");

            // Добавим намеренный дубликат
            var root = new FolderComposite("TestDuplicates", "");
            var folderA = new FolderComposite("folderA", root.Path);
            var folderB = new FolderComposite("folderB", root.Path);
            folderA.Add(new FileLeaf("data.txt", folderA.Path, 100));
            folderA.Add(new FileLeaf("config.json", folderA.Path, 200));
            folderB.Add(new FileLeaf("data.txt", folderB.Path, 150));   // дубликат!
            folderB.Add(new FileLeaf("unique.log", folderB.Path, 50));
            root.Add(folderA);
            root.Add(folderB);

            facade.FindDuplicates(root);

            // Сценарий E: Удаление бэкапа
            Console.WriteLine("\n▶ E. Удаление резервной копии");
            facade.DeleteBackup("v1.0-release");
        }

        // ────── Вспомогательные методы UI ──────

        static void PrintHeader()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║        ЛАБОРАТОРНАЯ РАБОТА: ПАТТЕРНЫ ПРОЕКТИРОВАНИЯ          ║");
            Console.WriteLine("║        Composite  •  Adapter  •  Facade                      ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        static void PrintDemoHeader(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(new string('═', 65));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  {title}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(new string('═', 65));
            Console.ResetColor();
            Console.WriteLine();
        }

        static void PrintFooter()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  ✅  Демонстрация всех паттернов завершена успешно           ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }
    }
}
