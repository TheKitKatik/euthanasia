using System.Text;

namespace FileSystemLab.Composite
{
    public class FileLeaf : IFileSystemComponent
    {
        public string Name { get; private set; }
        public string Path { get; private set; }
        public long Size { get; private set; }
        public string Content { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ModifiedAt { get; private set; }

        public FileLeaf(string name, string parentPath, long size = 0, string content = "")
        {
            Name = name;
            Path = System.IO.Path.Combine(parentPath, name);
            Size = size;
            Content = content;
            CreatedAt = DateTime.Now;
            ModifiedAt = DateTime.Now;
        }

        public void UpdateContent(string newContent)
        {
            Content = newContent;
            Size = Encoding.UTF8.GetByteCount(newContent);
            ModifiedAt = DateTime.Now;
        }
        
        public long GetSize() => Size;

        public void Display(int depth = 0)
        {
            string indent = new string(' ', depth * 3);
            string sizeStr = FormatSize(Size);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{indent}📄 {Name} ({sizeStr})");
            Console.ResetColor();
        }

        public void Delete()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[DELETE] Файл удалён: {Path}");
            Console.ResetColor();
        }

        public IFileSystemComponent Copy(ICompositeFolder destination)
        {
            var copy = new FileLeaf(Name, destination.Path, Size, Content);
            destination.Add(copy);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[COPY] {Path} → {copy.Path}");
            Console.ResetColor();
            return copy;
        }

        public void Accept(IFileSystemVisitor visitor) => visitor.VisitFile(this);

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
            return $"{bytes / (1024.0 * 1024 * 1024):F1} GB";
        }

        public override string ToString() => $"File({Name}, {FormatSize(Size)})";
    }
}
