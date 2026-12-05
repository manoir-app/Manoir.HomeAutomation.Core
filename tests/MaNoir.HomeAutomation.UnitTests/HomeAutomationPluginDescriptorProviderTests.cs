using MaNoir.Core.Contracts.Models.Contributions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace MaNoir.HomeAutomation.UnitTests;

[TestClass]
public sealed class HomeAutomationPluginDescriptorProviderTests
{
    [TestMethod]
    public void Create_ShouldShowThePagesInTheHomeDomain()
    {
        ContributionDefinition contribution = HomeAutomationPluginDescriptorProvider.Create("1.0.0").Contributions.Single();

        CollectionAssert.AreEqual(new[] { "home" }, contribution.AdminUi.Domains);
        Assert.IsTrue(contribution.AdminUi.Pages.All(page => page.Labels.ContainsKey("en") && page.Labels.ContainsKey("fr-FR")));
    }

    [TestMethod]
    public void Create_ShouldDeclareExactlyTheFrontRoutesAndTheManifestPaths()
    {
        string[] descriptorPaths = [.. HomeAutomationPluginDescriptorProvider.Create("1.0.0").Contributions.Single()
            .AdminUi.Pages.Select(page => page.RelativePath).Order(StringComparer.Ordinal)];
        string repositoryRoot = FindRepositoryRoot();

        // The navigation links straight to these routes, so they must exist in the Front's router.
        string frontSource = File.ReadAllText(Path.Combine(repositoryRoot, "ui", "MaNoir.HomeAutomation.AdminUi.Front", "src", "main.tsx"));
        string[] frontRoutes = [.. Regex.Matches(frontSource, @"\bpath: '(?<path>/[^']+)'").Select(match => match.Groups["path"].Value).Order(StringComparer.Ordinal)];

        // manoir.plugin.yaml is kept in sync by hand (see the repository instructions).
        string manifest = File.ReadAllText(Path.Combine(repositoryRoot, "manoir.plugin.yaml"));
        string[] manifestPaths = [.. Regex.Matches(manifest, @"relativePath: (?<path>\S+)").Select(match => match.Groups["path"].Value).Order(StringComparer.Ordinal)];

        CollectionAssert.AreEqual(frontRoutes, descriptorPaths);
        CollectionAssert.AreEqual(descriptorPaths, manifestPaths);
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "manoir.plugin.yaml")))
            directory = directory.Parent;

        Assert.IsNotNull(directory, "The repository root (manoir.plugin.yaml) was not found above the test output folder.");
        return directory.FullName;
    }
}
