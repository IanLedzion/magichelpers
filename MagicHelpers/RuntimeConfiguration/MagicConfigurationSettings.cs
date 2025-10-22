//-----------------------------------------------------------------------
// <copyright file="MagicConfigurationSettings.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace Damara.MagicHelpers.RuntimeConfiguration;

/// <summary>
/// Represents a collection of runtime configuration settings.
/// </summary>
[XmlRoot(ElementName = "ConfigurationSettings", Namespace = "http://schemas.axidia.com/2020/03/RuntimeConfiguration")]
public class MagicConfigurationSettings
{
    /// <summary>
    /// The settings file.
    /// </summary>
    public const string SettingsFile = "ConfigurationSettings.xml";

    /// <summary>
    /// Gets or sets the configuration settings sets.
    /// </summary>
    [XmlArray("SettingsSets")]
    [XmlArrayItem("SettingsSet")]
    public SettingsSet[] SettingsSets { get; set; }

    /// <summary>
    /// Loads a configuration settings collection from a file.
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    /// <returns>A collection of configuration settings.</returns>
    public static MagicConfigurationSettings LoadFromFile(string fileName)
    {
        MagicConfigurationSettings config;

        var serializer = new XmlSerializer(typeof(MagicConfigurationSettings));
        using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
        {
            var reader = XmlReader.Create(fs);

            config = (MagicConfigurationSettings)serializer.Deserialize(reader);

            fs.Close();
        }

        return config;
    }

    /// <summary>
    /// Gets a <see cref="SettingsSet"/> from the given name.
    /// </summary>
    /// <param name="name">The settings set name.</param>
    /// <returns>A settings set.</returns>
    public SettingsSet GetSettingsSetByName(string name)
    {
        return this.SettingsSets.FirstOrDefault(e => string.Equals(e.Name, name, StringComparison.CurrentCultureIgnoreCase));
    }
}
