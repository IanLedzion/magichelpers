//-----------------------------------------------------------------------
// <copyright file="MagicRuntimeConfiguration.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.IO;

namespace Damara.MagicHelpers.RuntimeConfiguration;

/// <summary>
/// Base class for all runtime configuration settings.
/// </summary>
public class MagicRuntimeConfiguration
{
    /// <summary>
    /// The user preferences file.
    /// </summary>
    public const string UserSettingsFile = "UserSettings.xml";

    /// <summary>
    /// Gets the configuration settings.
    /// </summary>
    public MagicConfigurationSettings ConfigurationSettings { get; private set; }

    /// <summary>
    /// Gets the user configuration directory.
    /// </summary>
    public string UserConfigurationDirectory { get; private set; }

    /// <summary>
    /// Gets the user settings.
    /// </summary>
    public MagicUserSettings UserSettings { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the release information has changed since the last load.
    /// </summary>
    public bool ReleaseInfoChanged { get; private set; }

    /// <summary>
    /// Creates the configuration.
    /// </summary>
    /// <param name="applicationGuid">The application unique identifier.</param>
    /// <param name="releaseInfo">The current release information.</param>
    /// <returns>
    /// A configuration instance.
    /// </returns>
    public static MagicRuntimeConfiguration CreateConfiguration(string applicationGuid, string releaseInfo)
    {
        var config = new MagicRuntimeConfiguration();

        var configurationSettingsFile = Path.Combine("Config", MagicConfigurationSettings.SettingsFile);
        config.ConfigurationSettings = MagicConfigurationSettings.LoadFromFile(configurationSettingsFile);

        config.UserConfigurationDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MSE", "{" + applicationGuid.ToUpper() + "}");
        config.UserSettings = MagicUserSettings.LoadFromFile(Path.Combine(config.UserConfigurationDirectory, UserSettingsFile));

        config.ReleaseInfoChanged = releaseInfo != config.UserSettings.ReleaseInfo;
        config.UserSettings.ReleaseInfo = releaseInfo;
        config.UserSettings.SaveToFile();

        return config;
    }

    /// <summary>
    /// Sets the active settings set.
    /// </summary>
    /// <param name="settingsSet">The settings set.</param>
    public void SetActiveSettings(SettingsSet settingsSet)
    {
        this.UserSettings.ActiveSettingsSetName = settingsSet.Name;
        this.UserSettings.SaveToFile();
    }
}
