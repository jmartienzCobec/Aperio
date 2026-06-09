using System.IO;
using Aperio.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

public static class CodeScanner
{
    private static readonly HashSet<string> ExcludedDirs = ["bin", "obj", ".git", "node_modules", "dist"];
    private static readonly HashSet<string> CodeExtensions = [".cs", ".js", ".ts", ".py", ".go"];

    public static ProjectMetadata ScanProject(string rootPath)
    {
        var fullPath = Path.GetFullPath(rootPath);
        var metadata = new ProjectMetadata
        {
            ProjectName = Path.GetFileName(fullPath) ?? "Project"
        };

        foreach (var filePath in Directory.EnumerateFiles(fullPath, "*.*", SearchOption.AllDirectories))
        {
            var directorySegments = filePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (directorySegments.Any(ExcludedDirs.Contains))
                continue;

            var ext = Path.GetExtension(filePath);
            if (!CodeExtensions.Contains(ext))
                continue;

            var relativePath = Path.GetRelativePath(fullPath, filePath);
            var content = File.ReadAllText(filePath);
            var fileMetadata = new FileMetadata
            {
                RelativePath = relativePath,
                Content = content
            };

            if (ext.Equals(".cs", StringComparison.OrdinalIgnoreCase))
                fileMetadata.Types = ExtractCSharpStructure(content);

            metadata.Files.Add(fileMetadata);
        }

        return metadata;
    }

    public static IEnumerable<(string Path, string Content)> ScanRepository(string rootPath)
    {
        foreach (var file in ScanProject(rootPath).Files)
            yield return (file.RelativePath, file.Content);
    }

    private static List<TypeMetadata> ExtractCSharpStructure(string source)
    {
        var types = new List<TypeMetadata>();
        var tree = CSharpSyntaxTree.ParseText(source);
        var root = tree.GetRoot();

        foreach (var typeDecl in root.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.TypeDeclarationSyntax>())
        {
            var kind = typeDecl.Kind().ToString().Replace("Declaration", "");
            var members = new List<string>();
            foreach (var member in typeDecl.Members)
            {
                switch (member)
                {
                    case Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax method:
                        members.Add(method.Identifier.Text);
                        break;
                    case Microsoft.CodeAnalysis.CSharp.Syntax.ConstructorDeclarationSyntax ctor:
                        members.Add(ctor.Identifier.Text);
                        break;
                    case Microsoft.CodeAnalysis.CSharp.Syntax.OperatorDeclarationSyntax op:
                        members.Add(op.OperatorToken.Text);
                        break;
                }
            }
            members = members.Distinct().ToList();

            types.Add(new TypeMetadata
            {
                Name = typeDecl.Identifier.Text,
                Kind = kind,
                Members = members
            });
        }

        return types;
    }
}
