namespace TaskHub.Tests.Architecture;

public class ProjectDependencyTests
{
    private const string Api = "TaskHub.Api";
    private const string Application = "TaskHub.Application";
    private const string Infrastructure = "TaskHub.Infrastructure";
    private const string Tests = "TaskHub.Tests";

    private static readonly ProjectGraph Graph = ProjectGraph.Load();

    public static TheoryData<string, string[]> ProductionProjectRules => new()
    {
        { Application, [] },
        { Infrastructure, [Application] },
        { Api, [Application, Infrastructure] },
    };

    [Fact]
    public void Graph_contains_all_solution_projects()
    {
        Assert.Equivalent(new[] { Api, Application, Infrastructure, Tests }, Graph.Projects);
    }

    [Theory]
    [MemberData(nameof(ProductionProjectRules))]
    public void Production_project_declares_only_allowed_references(string project, string[] allowed)
    {
        var forbidden = Graph.DirectReferences(project).Except(allowed).ToArray();

        Assert.True(forbidden.Length == 0, $"{project} must not reference: {string.Join(", ", forbidden)}");
    }

    [Theory]
    [MemberData(nameof(ProductionProjectRules))]
    public void Production_project_depends_only_on_allowed_projects_transitively(string project, string[] allowed)
    {
        var forbidden = Graph.AllReferences(project).Except(allowed).ToArray();

        Assert.True(forbidden.Length == 0, $"{project} must not depend (transitively) on: {string.Join(", ", forbidden)}");
    }

    [Fact]
    public void Application_does_not_reference_any_other_solution_project()
    {
        Assert.Empty(Graph.DirectReferences(Application));
    }

    [Theory]
    [InlineData(Api)]
    [InlineData(Application)]
    [InlineData(Infrastructure)]
    public void Production_project_does_not_reference_tests(string project)
    {
        Assert.DoesNotContain(Tests, Graph.AllReferences(project));
    }
}
