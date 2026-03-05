using System.Text;

namespace FileSystemLab.Adapter
{
    internal class CloudStorageApi
    {
        private readonly Dictionary<string, CloudObject> _objects = new();
        private readonly string _bucketName;

        public CloudStorageApi(string bucketName)
        {
            _bucketName = bucketName;
        }

        public record CloudObject(string Key, string Body, long ContentLength, string ContentType, DateTime UploadedAt);
        
        public List<CloudObject> ListObjects(string prefix = "") =>
            _objects.Values.Where(o => o.Key.StartsWith(prefix)).ToList();

        public CloudObject? GetObject(string key) =>
            _objects.TryGetValue(key, out var obj) ? obj : null;

        public void PutObject(string key, string body, string contentType = "text/plain")
        {
            _objects[key] = new CloudObject(
                key, body,
                Encoding.UTF8.GetByteCount(body),
                contentType,
                DateTime.UtcNow);
        }

        public bool DeleteObject(string key) => _objects.Remove(key);

        public void DeletePrefix(string prefix)
        {
            var keys = _objects.Keys.Where(k => k.StartsWith(prefix)).ToList();
            keys.ForEach(k => _objects.Remove(k));
        }

        public bool ObjectExists(string key) => _objects.ContainsKey(key);
        public string BucketName => _bucketName;
    }
    
    public class CloudStorageAdapter : IFileSystemAdapter
    {
        private readonly CloudStorageApi _cloudApi;

        public string SystemName => $"☁️  Облако [{_cloudApi.BucketName}]";

        public CloudStorageAdapter(string bucketName = "my-backup-bucket")
        {
            _cloudApi = new CloudStorageApi(bucketName);
            Seed();
        }

        private void Seed()
        {
            _cloudApi.PutObject("backups/2024-01-01/config.json", "{\"version\": 1, \"app\": \"FileSystemLab\"}");
            _cloudApi.PutObject("backups/2024-01-01/database.sql", "-- SQL dump\nCREATE TABLE users (id INT PRIMARY KEY);");
            _cloudApi.PutObject("backups/2024-06-15/config.json", "{\"version\": 2, \"app\": \"FileSystemLab\"}");
            _cloudApi.PutObject("shared/readme.txt", "Это общая папка проекта.");
        }
        

        public IEnumerable<FileSystemEntry> ListContents(string path)
        {
            string prefix = NormalizePath(path);
            if (!string.IsNullOrEmpty(prefix) && !prefix.EndsWith("/"))
                prefix += "/";

            var objects = _cloudApi.ListObjects(prefix);
            
            var directFiles = new List<FileSystemEntry>();
            var virtualDirs = new HashSet<string>();

            foreach (var obj in objects)
            {
                string relative = obj.Key[prefix.Length..];
                int slashIdx = relative.IndexOf('/');

                if (slashIdx < 0)
                {
                    directFiles.Add(new FileSystemEntry(
                        Name: relative,
                        FullPath: "/" + obj.Key,
                        IsDirectory: false,
                        Size: obj.ContentLength,
                        LastModified: obj.UploadedAt));
                }
                else
                {
                    virtualDirs.Add(relative[..slashIdx]);
                }
            }

            foreach (var dir in virtualDirs)
                yield return new FileSystemEntry(dir, "/" + prefix + dir, true, 0, DateTime.UtcNow);

            foreach (var f in directFiles)
                yield return f;
        }

        public string ReadFile(string path)
        {
            var obj = _cloudApi.GetObject(NormalizePath(path))
                ?? throw new FileNotFoundException($"Объект не найден в облаке: {path}");
            return obj.Body;
        }

        public void WriteFile(string path, string content)
        {
            string key = NormalizePath(path);
            string contentType = path.EndsWith(".json") ? "application/json" : "text/plain";
            _cloudApi.PutObject(key, content, contentType);
        }

        public void Delete(string path)
        {
            string key = NormalizePath(path);
            if (!_cloudApi.DeleteObject(key))
                _cloudApi.DeletePrefix(key + "/");
        }

        public void CreateDirectory(string path)
        {
            string key = NormalizePath(path).TrimEnd('/') + "/.keep";
            _cloudApi.PutObject(key, "", "application/octet-stream");
        }

        public bool Exists(string path)
        {
            string key = NormalizePath(path);
            return _cloudApi.ObjectExists(key) ||
                   _cloudApi.ListObjects(key + "/").Count > 0;
        }

        public FileSystemEntry GetInfo(string path)
        {
            string key = NormalizePath(path);
            var obj = _cloudApi.GetObject(key);
            if (obj != null)
                return new FileSystemEntry(obj.Key.Split('/').Last(), "/" + key, false, obj.ContentLength, obj.UploadedAt);

            if (_cloudApi.ListObjects(key + "/").Count > 0)
                return new FileSystemEntry(key.Split('/').Last(), "/" + key, true, 0, DateTime.UtcNow);

            throw new FileNotFoundException($"Путь не найден в облаке: {path}");
        }

        private static string NormalizePath(string path) =>
            path.TrimStart('/');
    }
}
