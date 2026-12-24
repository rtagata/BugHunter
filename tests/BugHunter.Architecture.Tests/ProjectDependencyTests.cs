using System.Xml.Linq;

namespace BugHunter.Architecture.Tests;

/// <summary>
/// Verifies the production project-reference graph against the approved Clean Architecture boundaries.
/// The test reads project metadata rather than loading application code, so it remains independent of
/// production assemblies and can detect forbidden references before runtime.
/// </summary>
public sealed class ProjectDependencyTests
{
    /// <summary>
    /// Fails when a production project is missing or references anything outside its allowed inner layers.
    /// </summary>
    [Fact]
    public void ProductionProjectsReferenceOnlyTheirAllowedDependencies()
    {
        var root = FindSolutionRoot();
        var expected = new Dictionary<string, string[]>
        {
            ["BugHunter.Domain"] = [],
            ["BugHunter.Application"] = ["BugHunter.Domain"],
            ["BugHunter.Infrastructure"] = ["BugHunter.Application", "BugHunter.Domain"],
            ["BugHunter.Api"] = ["BugHunter.Application", "BugHunter.Infrastructure"],
            ["BugHunter.Worker"] = ["BugHunter.Application", "BugHunter.Infrastructure"],
            ["BugHunter.McpServer"] = ["BugHunter.Application", "BugHunter.Infrastructure"]
        };
        var projectFiles = Directory.GetFiles(Path.Combine(root, "src"), "*.csproj", SearchOption.AllDirectories);
        var actual = projectFiles.ToDictionary(
            path => Path.GetFileNameWithoutExtension(path),
            GetProjectReferences);

        Assert.Equal(expected.Keys.Order(), actual.Keys.Order());

        foreach (var (project, allowedReferences) in expected)
        {
            Assert.Equal(allowedReferences.Order(), actual[project].Order());
        }
    }

    /// <summary>
    /// Finds the repository root by walking upward from the test assembly until the solution file is found.
    /// </summary>
    /// <returns>The absolute directory containing <c>BugHunter.sln</c>.</returns>
    /// <exception cref="DirectoryNotFoundException">Thrown when the test assembly is outside the solution tree.</exception>
    private static string FindSolutionRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "BugHunter.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate BugHunter.sln from the test assembly directory.");
    }

    /// <summary>
    /// Reads and returns the direct project references declared by one production project file.
    /// </summary>
    /// <param name="projectPath">Absolute path to the project file to inspect.</param>
    /// <returns>Project names referenced directly by the project file.</returns>
    private static string[] GetProjectReferences(string projectPath)
    {
        var document = XDocument.Load(projectPath);

        return document
            .Descendants("ProjectReference")
            .Select(reference => Path.GetFileNameWithoutExtension(
                (string?)reference.Attribute("Include")
                ?? throw new InvalidDataException("A project reference is missing its Include path."))!)
            .ToArray();
    }
}
