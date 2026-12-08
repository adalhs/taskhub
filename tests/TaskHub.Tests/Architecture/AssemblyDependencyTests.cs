using System.Reflection;

namespace TaskHub.Tests.Architecture;

// Complements the project-file checks: the compiler omits unused references from
// assemblies, so these only catch references that are actually used.
public class AssemblyDependencyTests
{
    [Theory]
    [InlineData("TaskHub.Application")]
    [InlineData("TaskHub.Infrastructure", "TaskHub.Application")]
    [InlineData("TaskHub.Api", "TaskHub.Application", "TaskHub.Infrastructure")]
    public void Assembly_references_only_allowed_solution_assemblies(string assemblyName, params string[] allowed)
    {
        var forbidden = Assembly.Load(assemblyName)
            .GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .OfType<string>()
            .Where(name => name.StartsWith("TaskHub.", StringComparison.Ordinal))
            .Except(allowed)
            .ToArray();

        Assert.True(forbidden.Length == 0, $"{assemblyName} must not reference: {string.Join(", ", forbidden)}");
    }
}
