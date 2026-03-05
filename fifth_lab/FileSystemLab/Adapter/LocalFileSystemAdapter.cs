using System.Text;

namespace FileSystemLab.Adapter
{
    internal class LegacyLocalFileSystem
    {
        private readonly Dictionary<string, string> _files = new();
        private readonly HashSet<string> _directories = new();

        public LegacyLocalFileSystem()
        {
            _directories.Add("/");
            _directories.Add("/home");
            _directories.Add("/home/user");
        }

        // Нестандартные имена методов (Adaptee interface)
        public string[] GetDirectoryListing(string dirPath) =>
            _files.Keys.Concat(_directories)
                  .Where(p => GetParent(p) == dirPath && p != dirPath)
                  .ToArray();

        public byte[] FetchFileData(string filePath) =>
            _files.TryGetValue(filePath, out var content)
                ? Encoding.UTF8.GetBytes(content)
                : throw new FileNotFoundException($"Файл не найден: {filePath}");

        public void StoreFileData(string filePath, byte[] data)
        {
            _files[filePath] = Encoding.UTF8.GetString(data);
            // Автоматически создаём родительскую папку
            var parent = GetParent(filePath);
            if (!string.IsNullOrEmpty(parent)) _directories.Add(parent);
        }

        public void RemovePath(string path)
        {
            _files.Remove(path);
            _directories.Remove(path);
            // Удаляем всё вложенное
            var toRemove = _files.Keys.Concat(_directories)
                .Where(p => p.StartsWith(path + "/")).ToList();
            toRemove.ForEach(p => { _files.Remove(p); _directories.Remove(p); });
        }

        public void MakeDirectory(string path) => _directories.Add(path);

        public bool PathExists(string path) =>
            _files.ContainsKey(path) || _directories.Contains(path);

        public long GetFileSize(string filePath) =>
            _files.TryGetValue(filePath, out var c)
                ? Encoding.UTF8.GetByteCount(c) : 0;

        public bool IsDir(string path) => _directories.Contains(path);

        public DateTime GetLastModified(string path) => DateTime.Now.AddDays(-1);

        private static string GetParent(string path)
        {
            var idx = path.LastIndexOf('/');
            return idx <= 0 ? "/" : path[..idx];
        }
    }
    
    public class LocalFileSystemAdapter : IFileSystemAdapter
    {
        private readonly LegacyLocalFileSystem _legacyFs;

        public string SystemName => "💻 Локальная ФС";

        public LocalFileSystemAdapter()
        {
            _legacyFs = new LegacyLocalFileSystem();
            
            Seed();
        }

        private void Seed()
        {
            _legacyFs.MakeDirectory("/home/user/documents");
            _legacyFs.MakeDirectory("/home/user/photos");
            _legacyFs.StoreFileData("/home/user/documents/readme.txt",
                System.Text.Encoding.UTF8.GetBytes("Добро пожаловать в FileSystemLab!\nЭто учебный проект."));
            _legacyFs.StoreFileData("/home/user/documents/notes.md",
                System.Text.Encoding.UTF8.GetBytes("# Заметки\n- Паттерн Composite\n- Паттерн Adapter\n- Паттерн Facade"));
            _legacyFs.StoreFileData("/home/user/photos/vacation.jpg",
                System.Text.Encoding.UTF8.GetBytes("[binary jpeg data placeholder — 2.4 MB]"));
        }

        public IEnumerable<FileSystemEntry> ListContents(string path)
        {
            var entries = _legacyFs.GetDirectoryListing(path);
            foreach (var entry in entries)
            {
                bool isDir = _legacyFs.IsDir(entry);
                yield return new FileSystemEntry(
                    Name: entry.Split('/').Last(),
                    FullPath: entry,
                    IsDirectory: isDir,
                    Size: isDir ? 0 : _legacyFs.GetFileSize(entry),
                    LastModified: _legacyFs.GetLastModified(entry)
                );
            }
        }

        public string ReadFile(string path)
        {
            var bytes = _legacyFs.FetchFileData(path);
            return System.Text.Encoding.UTF8.GetString(bytes);
        }

        public void WriteFile(string path, string content)
        {
            _legacyFs.StoreFileData(path, System.Text.Encoding.UTF8.GetBytes(content));
        }

        public void Delete(string path) => _legacyFs.RemovePath(path);

        public void CreateDirectory(string path) => _legacyFs.MakeDirectory(path);

        public bool Exists(string path) => _legacyFs.PathExists(path);

        public FileSystemEntry GetInfo(string path)
        {
            if (!_legacyFs.PathExists(path))
                throw new FileNotFoundException($"Путь не найден: {path}");

            bool isDir = _legacyFs.IsDir(path);
            return new FileSystemEntry(
                Name: path.Split('/').Last(),
                FullPath: path,
                IsDirectory: isDir,
                Size: isDir ? 0 : _legacyFs.GetFileSize(path),
                LastModified: _legacyFs.GetLastModified(path)
            );
        }
    }
}
