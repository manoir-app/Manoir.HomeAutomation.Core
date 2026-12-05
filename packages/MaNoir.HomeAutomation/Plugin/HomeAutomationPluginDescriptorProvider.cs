using MaNoir.Core.Contracts.Models.Contributions;
using MaNoir.Core.Contracts.Models.Authorization;
using System.Collections.Generic;

namespace MaNoir.HomeAutomation;

public static class HomeAutomationPluginDescriptorProvider
{
    public const string PluginId = "home-automation";
    public const string RepositoryUrl = "https://github.com/manoir-app/Manoir.HomeAutomation.Core";

    public static PluginDescriptor Create(string version)
    {
        string resolvedVersion = version;
        if (string.IsNullOrWhiteSpace(resolvedVersion))
            resolvedVersion = "0.0.0";

        return new PluginDescriptor()
        {
            Id = PluginId,
            Label = "Home Automation",
            Version = resolvedVersion,
            Description = "Root home automation capabilities for local protocols and scenarios.",
            Publisher = "MaNoir",
            RepositoryUrl = RepositoryUrl,
            DependencyRepositoryUrls = [],
            AccessZones =
            [
                new AccessZoneDefinition()
                {
                    Id = "home-automation.admin-ui",
                    Label = "Home Automation administration",
                    Description = "Access to the Home Automation administration page."
                }
            ],
            Contributions =
            [
                new ContributionDefinition()
                {
                    Id = "home-automation.admin.pages",
                    Kind = ContributionKind.AdminUiPage,
                    Label = "Home Automation",
                    Description = "Home Automation administration pages.",
                    CanCreateInstances = false,
                    CanInstallMultipleTimes = false,
                    Tags = ["home-automation"],
                    AdminUi = new AdminUiContributionDefinitionData()
                    {
                        Domains = ["home"],
                        AccessZoneId = "home-automation.admin-ui",
                        RequiredAccessLevel = AccessLevel.Read,
                        Pages =
                        [
                            // Paths are the Front's routes, relative to the module: the Core navigation adds the deployment prefix.
                            Page("Space", "Overview", "/space/overview", "gauge", "Overview", "Vue d'ensemble"),
                            Page("Space", "Rooms", "/space/rooms", "map-pin", "Zones and rooms", "Zones et pièces"),
                            Page("Space", "Devices", "/space/devices", "plug", "Devices", "Appareils"),
                            Page("Space", "People", "/space/people", "users", "People", "Personnes"),
                            Page("Space", "Scenes", "/space/scenes", "grid", "Scenes", "Scènes"),
                            Page("Configuration", "Integrations", "/configuration/integrations", "puzzle", "Integrations", "Intégrations"),
                            Page("Configuration", "Automations", "/configuration/automations", "pulse", "Automations", "Automatisations"),
                            Page("Configuration", "Dashboards", "/configuration/dashboards", "monitor", "Dashboards", "Dashboards"),
                            Page("Configuration", "Entities", "/configuration/entities", "package", "Entities", "Entités"),
                            Page("Administration", "Logs", "/administration/logs", "file-text", "Logs", "Journaux"),
                            Page("Administration", "Settings", "/administration/settings", "sliders", "Settings", "Réglages"),
                        ]
                    }
                }
            ],
        };
    }

    private static AdminUiPageDefinition Page(string category, string name, string relativePath, string icon, string labelEn, string labelFr)
    {
        return new AdminUiPageDefinition()
        {
            Category = category,
            Name = name,
            Icon = icon,
            RelativePath = relativePath,
            Labels = new Dictionary<string, string>()
            {
                ["en"] = labelEn,
                ["fr-FR"] = labelFr
            }
        };
    }
}
