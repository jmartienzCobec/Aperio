namespace Aperio.Models;

public sealed class ProjectMetadata
{
    public string ProjectName { get; set; } = "";
    public List<FileMetadata> Files { get; set; } = [];
}

public sealed class FileMetadata
{
    public string RelativePath { get; set; } = "";
    public string Content { get; set; } = "";
    public List<TypeMetadata> Types { get; set; } = [];
}

public sealed class TypeMetadata
{
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "";
    public List<string> Members { get; set; } = [];
}
