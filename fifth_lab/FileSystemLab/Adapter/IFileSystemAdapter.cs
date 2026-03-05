namespace FileSystemLab.Adapter
{
    public interface IFileSystemAdapter
    {
        string SystemName { get; }
        
        IEnumerable<FileSystemEntry> ListContents(string path);
        
        string ReadFile(string path);
        
        void WriteFile(string path, string content);
        
        void Delete(string path);
        
        void CreateDirectory(string path);
        
        bool Exists(string path);
        
        FileSystemEntry GetInfo(string path);
    }
    
    public record FileSystemEntry(
        string Name,
        string FullPath,
        bool IsDirectory,
        long Size,
        DateTime LastModified
    )
    {
        public override string ToString()
        {
            string type = IsDirectory ? "DIR " : "FILE";
            string size = IsDirectory ? "---" : $"{Size,10} B";
            return $"[{type}] {size}  {LastModified:yyyy-MM-dd HH:mm}  {FullPath}";
        }
    }
}
