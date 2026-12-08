using System.Xml.Linq;

namespace TaskHub.Tests.Architecture;

/// <summary>
/// The solution's project reference graph, built from the declared
/// <c>ProjectReference</c> items in each project file.
/// </summary>
internal sealed class ProjectGraph
{
    private readonly Dictionary<string, HashSet<string>> _directReferences;

    private ProjectGraph(Dictionary<string, HashSet<string>> directReferences)
    {
        _directReferences = directReferences;
    }

    public IReadOnlyCollection<string> Projects => _directReferences.Keys;

    public static ProjectGraph Load()
    {
        var root = FindRepositoryRoot();
        var projectFiles = new[] { "src", "tests" }
            .SelectMany(folder => Directory.EnumerateFiles(Path.Combine(root, folder), "*.csproj", SearchOption.AllDirectories));

        var graph = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var projectFile in projectFiles)
        {
            var references = XDocument.Load(projectFile)
                .Descendants("ProjectReference")
                .Select(element => element.Attribute("Include")?.Value)
                .OfType<string>()
                .Select(include => Path.GetFileNameWithoutExtension(include.Replace('\\', '/')))
                .ToHashSet(StringComparer.Ordinal);

            graph[Path.GetFileNameWithoutExtension(projectFile)] = references;
        }

        return new ProjectGraph(graph);
    }

    public IReadOnlySet<string> DirectReferences(string project) => _directReferences[project];

    public IReadOnlySet<string> AllReferences(string project)
    {
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<string>(_directReferences[project]);

        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (!visited.Add(current))
            {
                continue;
            }

            if (_directReferences.TryGetValue(current, out var next))
            {
                foreach (var reference in next)
                {
                    pending.Push(reference);
                }
            }
        }

        return visited;
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not locate the repository root (global.json) from the test output directory.");
    }
}
