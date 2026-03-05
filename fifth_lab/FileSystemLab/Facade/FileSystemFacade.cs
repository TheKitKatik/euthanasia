using FileSystemLab.Adapter;
using FileSystemLab.Composite;

namespace FileSystemLab.Facade
{
    public class FileSystemFacade
    {
        private readonly IFileSystemAdapter _localAdapter;
        private readonly IFileSystemAdapter _cloudAdapter;

        public FileSystemFacade(IFileSystemAdapter localAdapter, IFileSystemAdapter cloudAdapter)
        {
            _localAdapter = localAdapter;
            _cloudAdapter = cloudAdapter;
        }
        
        public FolderComposite BuildTreeFromAdapter(IFileSystemAdapter adapter, string rootPath, string rootName)
        {
            PrintSection($"Построение дерева из {adapter.SystemName}");
            var root = new FolderComposite(rootName, "");
            BuildTreeRecursive(adapter, rootPath, root);

            var (files, folders) = root.CountItems();
            Console.WriteLine($"  ✅ Дерево построено: {files} файлов, {folders} папок, размер: {FormatSize(root.GetSize())}");
            return root;
        }

        private void BuildTreeRecursive(IFileSystemAdapter adapter, string path, FolderComposite parentNode)
        {
            try
            {
                foreach (var entry in adapter.ListContents(path))
                {
                    if (entry.IsDirectory)
                    {
                        var subFolder = new FolderComposite(entry.Name, parentNode.Path);
                        parentNode.Add(subFolder);
                        BuildTreeRecursive(adapter, entry.FullPath, subFolder);
                    }
                    else
                    {
                        string content = "";
                        try { content = adapter.ReadFile(entry.FullPath); } catch { }

                        var file = new FileLeaf(entry.Name, parentNode.Path, entry.Size, content);
                        parentNode.Add(file);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"  ⚠️  Ошибка при чтении '{path}': {ex.Message}");
                Console.ResetColor();
            }
        }
        
        public SyncResult SynchronizeToCloud(string localPath, string cloudPath)
        {
            PrintSection("Синхронизация: Локальная ФС → Облако");
            Console.WriteLine($"  Источник:    {_localAdapter.SystemName} :: {localPath}");
            Console.WriteLine($"  Назначение:  {_cloudAdapter.SystemName} :: {cloudPath}");
            Console.WriteLine();

            var result = new SyncResult();
            
            SyncRecursive(localPath, cloudPath, result);

            PrintSyncResult(result);
            return result;
        }

        private void SyncRecursive(string sourcePath, string destPath, SyncResult result)
        {
            if (!_cloudAdapter.Exists(destPath))
            {
                _cloudAdapter.CreateDirectory(destPath);
                result.CreatedFolders++;
            }

            foreach (var entry in _localAdapter.ListContents(sourcePath))
            {
                string destEntryPath = destPath.TrimEnd('/') + "/" + entry.Name;

                if (entry.IsDirectory)
                {
                    SyncRecursive(entry.FullPath, destEntryPath, result);
                }
                else
                {
                    bool exists = _cloudAdapter.Exists(destEntryPath);
                    try
                    {
                        string content = _localAdapter.ReadFile(entry.FullPath);
                        _cloudAdapter.WriteFile(destEntryPath, content);

                        if (exists)
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine($"  🔄 Обновлён:  {entry.FullPath}");
                            result.UpdatedFiles++;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"  ✚  Загружен:  {entry.FullPath}");
                            result.UploadedFiles++;
                        }
                        Console.ResetColor();
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"  ✗  Ошибка:    {entry.FullPath} — {ex.Message}");
                        Console.ResetColor();
                        result.Errors++;
                    }
                }
            }
        }
        
        public BackupResult CreateBackup(string localPath, string backupTag = "")
        {
            PrintSection("Создание резервной копии");

            string tag = string.IsNullOrEmpty(backupTag)
                ? DateTime.Now.ToString("yyyy-MM-dd_HH-mm")
                : backupTag;

            Console.WriteLine($"  Источник: {_localAdapter.SystemName} :: {localPath}");
            Console.WriteLine($"  Метка:    {tag}");
            Console.WriteLine();

            var tree = BuildTreeFromAdapter(_localAdapter, localPath, "backup_" + tag);
            
            long totalSize = tree.GetSize();
            var (fileCount, folderCount) = tree.CountItems();
            
            string cloudBackupPath = $"/backups/{tag}";
            string manifest = GenerateManifest(tree, tag);
            _cloudAdapter.CreateDirectory(cloudBackupPath);
            _cloudAdapter.WriteFile($"{cloudBackupPath}/MANIFEST.txt", manifest);
            
            var syncResult = SynchronizeToCloud(localPath, cloudBackupPath + "/data");

            var backupResult = new BackupResult(tag, cloudBackupPath, fileCount, folderCount, totalSize, syncResult);
            PrintBackupResult(backupResult);
            return backupResult;
        }
        
        public Dictionary<string, List<string>> FindDuplicates(FolderComposite root)
        {
            PrintSection("Поиск дубликатов в дереве");

            var finder = new DuplicateFinderVisitor();
            root.Accept(finder);

            var duplicates = finder.FilesByName
                .Where(kv => kv.Value.Count > 1)
                .ToDictionary(kv => kv.Key, kv => kv.Value);

            if (duplicates.Count == 0)
            {
                Console.WriteLine("  ✅ Дубликатов не найдено.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"  ⚠️  Найдено {duplicates.Count} имён с дубликатами:");
                foreach (var (name, paths) in duplicates)
                {
                    Console.WriteLine($"\n  📄 {name}:");
                    foreach (var p in paths)
                        Console.WriteLine($"     • {p}");
                }
                Console.ResetColor();
            }

            return duplicates;
        }
        
        public void DeleteBackup(string backupTag)
        {
            PrintSection($"Удаление резервной копии: {backupTag}");
            string path = $"/backups/{backupTag}";

            if (!_cloudAdapter.Exists(path))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"  ⚠️  Бэкап '{backupTag}' не найден.");
                Console.ResetColor();
                return;
            }

            _cloudAdapter.Delete(path);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✅ Бэкап '{backupTag}' успешно удалён из {_cloudAdapter.SystemName}");
            Console.ResetColor();
        }
        

        private string GenerateManifest(FolderComposite tree, string tag)
        {
            var (files, folders) = tree.CountItems();
            return $"""
                BACKUP MANIFEST
                ===============
                Tag:      {tag}
                Created:  {DateTime.Now:yyyy-MM-dd HH:mm:ss}
                Files:    {files}
                Folders:  {folders}
                Size:     {FormatSize(tree.GetSize())}
                Source:   {_localAdapter.SystemName}
                Target:   {_cloudAdapter.SystemName}
                """;
        }

        private static void PrintSection(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"┌─ {title} {'─',40}");
            Console.ResetColor();
        }

        private static void PrintSyncResult(SyncResult r)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  Итог синхронизации:");
            Console.WriteLine($"    Загружено файлов:  {r.UploadedFiles}");
            Console.WriteLine($"    Обновлено файлов:  {r.UpdatedFiles}");
            Console.WriteLine($"    Создано папок:     {r.CreatedFolders}");
            if (r.Errors > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"    Ошибок:            {r.Errors}");
            }
            Console.ResetColor();
        }

        private static void PrintBackupResult(BackupResult r)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✅ Резервная копия создана:");
            Console.WriteLine($"     Метка:     {r.Tag}");
            Console.WriteLine($"     Путь:      {r.CloudPath}");
            Console.WriteLine($"     Файлов:    {r.TotalFiles}");
            Console.WriteLine($"     Папок:     {r.TotalFolders}");
            Console.WriteLine($"     Размер:    {FormatSize(r.TotalSize)}");
            Console.ResetColor();
        }

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1048576) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1073741824) return $"{bytes / 1048576.0:F1} MB";
            return $"{bytes / 1073741824.0:F1} GB";
        }
    }
    

    public class SyncResult
    {
        public int UploadedFiles { get; set; }
        public int UpdatedFiles { get; set; }
        public int CreatedFolders { get; set; }
        public int Errors { get; set; }
    }

    public record BackupResult(
        string Tag, string CloudPath,
        int TotalFiles, int TotalFolders,
        long TotalSize, SyncResult Sync);

    internal class DuplicateFinderVisitor : Composite.IFileSystemVisitor
    {
        public Dictionary<string, List<string>> FilesByName { get; } = new();

        public void VisitFile(Composite.FileLeaf file)
        {
            if (!FilesByName.ContainsKey(file.Name))
                FilesByName[file.Name] = new List<string>();
            FilesByName[file.Name].Add(file.Path);
        }

        public void VisitFolder(Composite.FolderComposite folder) { }
    }
}
