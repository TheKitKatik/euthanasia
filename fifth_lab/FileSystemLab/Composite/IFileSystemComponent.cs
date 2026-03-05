namespace FileSystemLab.Composite
{
    public interface IFileSystemComponent
    {
        string Name { get; }
        string Path { get; }
        
        long GetSize();
        
        void Display(int depth = 0);
        
        void Delete();
        
        IFileSystemComponent Copy(ICompositeFolder destination);
        
        void Accept(IFileSystemVisitor visitor);
    }
    
    public interface ICompositeFolder : IFileSystemComponent
    {
        IReadOnlyList<IFileSystemComponent> Children { get; }

        void Add(IFileSystemComponent component);
        void Remove(IFileSystemComponent component);
        IFileSystemComponent? Find(string name);
    }
    
    public interface IFileSystemVisitor
    {
        void VisitFile(FileLeaf file);
        void VisitFolder(FolderComposite folder);
    }
}
