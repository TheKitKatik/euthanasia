namespace FileSystemLab.Composite
{
    public class FolderComposite : ICompositeFolder
    {
        private readonly List<IFileSystemComponent> _children = new();

        public string Name { get; private set; }
        public string Path { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public IReadOnlyList<IFileSystemComponent> Children => _children.AsReadOnly();

        public FolderComposite(string name, string parentPath = "")
        {
            Name = name;
            Path = string.IsNullOrEmpty(parentPath)
                ? name
                : System.IO.Path.Combine(parentPath, name);
            CreatedAt = DateTime.Now;
        }
        

        public void Add(IFileSystemComponent component)
        {
            if (_children.Any(c => c.Name == component.Name))
                throw new InvalidOperationException(
                    $"Элемент '{component.Name}' уже существует в папке '{Name}'.");
            _children.Add(component);
        }

        public void Remove(IFileSystemComponent component)
        {
            if (!_children.Remove(component))
                throw new InvalidOperationException(
                    $"Элемент '{component.Name}' не найден в папке '{Name}'.");
        }

        public IFileSystemComponent? Find(string name)
        {
            foreach (var child in _children)
            {
                if (child.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return child;

                if (child is ICompositeFolder folder)
                {
                    var found = folder.Find(name);
                    if (found != null) return found;
                }
            }
            return null;
        }
        
        public long GetSize() => _children.Sum(c => c.GetSize());
        
        public void Display(int depth = 0)
        {
            string indent = new string(' ', depth * 3);
            string sizeStr = FormatSize(GetSize());
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{indent}📁 {Name}/ [{_children.Count} эл., {sizeStr}]");
            Console.ResetColor();

            foreach (var child in _children)
                child.Display(depth + 1);
        }
        
        public void Delete()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"[DELETE] Начало удаления папки: {Path}");
            Console.ResetColor();
            
            foreach (var child in _children.ToList())
                child.Delete();

            _children.Clear();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[DELETE] Папка удалена: {Path}");
            Console.ResetColor();
        }
        
        public IFileSystemComponent Copy(ICompositeFolder destination)
        {
            var copyFolder = new FolderComposite(Name, destination.Path);
            destination.Add(copyFolder);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[COPY] Папка: {Path} → {copyFolder.Path}");
            Console.ResetColor();
            
            foreach (var child in _children)
                child.Copy(copyFolder);

            return copyFolder;
        }

        public void Accept(IFileSystemVisitor visitor)
        {
            visitor.VisitFolder(this);
            foreach (var child in _children)
                child.Accept(visitor);
        }
        

        public (int files, int folders) CountItems()
        {
            var counter = new CountVisitor();
            Accept(counter);
            return (counter.FileCount, counter.FolderCount - 1); // -1 исключаем корень
        }

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
            return $"{bytes / (1024.0 * 1024 * 1024):F1} GB";
        }

        public override string ToString() => $"Folder({Name}, {_children.Count} children)";
    }
    

    internal class CountVisitor : IFileSystemVisitor
    {
        public int FileCount { get; private set; }
        public int FolderCount { get; private set; }

        public void VisitFile(FileLeaf file) => FileCount++;
        public void VisitFolder(FolderComposite folder) => FolderCount++;
    }
}
