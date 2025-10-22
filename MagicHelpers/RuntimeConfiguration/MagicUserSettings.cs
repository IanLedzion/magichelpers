//-----------------------------------------------------------------------
// <copyright file="MagicUserSettings.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace Damara.MagicHelpers.RuntimeConfiguration;

/// <summary>
/// Represents user preferences.
/// </summary>
[XmlRoot(ElementName = "UserSettings", Namespace = "http://schemas.axidia.com/2017/12/UserSettings")]
public class MagicUserSettings
{
    /// <summary>
    /// Gets the settings file.
    /// </summary>
    [XmlIgnore]
    public string SettingsFile { get; private set; }

    /// <summary>
    /// Gets or sets the last loaded release information.
    /// </summary>
    [XmlElement]
    public string ReleaseInfo { get; set; }

    /// <summary>
    /// Gets or sets the name of active configuration settings set.
    /// </summary>
    [XmlElement]
    public string ActiveSettingsSetName { get; set; }

    /// <summary>
    /// Loads a <see cref="UserSettings"/> instance collection from a file.
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    /// <returns>A collection of configuration settings.</returns>
    public static MagicUserSettings LoadFromFile(string fileName)
    {
        MagicUserSettings config;

        if (!File.Exists(fileName))
        {
            config = new MagicUserSettings();
            config.ActiveSettingsSetName = string.Empty;
            config.ReleaseInfo = string.Empty;
        }
        else
        {
            var serializer = new XmlSerializer(typeof(MagicUserSettings));
            using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                var reader = XmlReader.Create(fs);

                config = (MagicUserSettings)serializer.Deserialize(reader);

                fs.Close();
            }
        }

        config.SettingsFile = fileName;

        return config;
    }

    /// <summary>
    /// Saves the current instance to the file name specified in the <c>SettingsFile</c> property.
    /// </summary>
    public void SaveToFile()
    {
        this.SaveToFile(this.SettingsFile);
    }

    /// <summary>
    /// Saves the current instance to file.
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    public void SaveToFile(string fileName)
    {
        // Check whether the directory exists and if not create it
        var directory = Path.GetDirectoryName(fileName);
        Directory.CreateDirectory(directory);

        // Serialise out the XML
        var serializer = new XmlSerializer(typeof(MagicUserSettings));

        using (var writer = new StreamWriter(fileName))
        {
            serializer.Serialize(writer, this);

            writer.Close();
        }

        this.SettingsFile = fileName;
    }
}
