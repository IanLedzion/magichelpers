//-----------------------------------------------------------------------
// <copyright file="SettingsSet.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.Linq;
using System.Xml.Serialization;

namespace Damara.MagicHelpers.RuntimeConfiguration;

/// <summary>
/// Represents a settings set.
/// </summary>
[Serializable]
public class SettingsSet
{
    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    [XmlAttribute]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
    [XmlAttribute]
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets the databases.
    /// </summary>
    [XmlArray("Databases")]
    [XmlArrayItem("Database")]
    public Database[] Databases { get; set; }

    /// <summary>
    /// Gets or sets the report server.
    /// </summary>
    [XmlElement]
    public ReportServer ReportServer { get; set; }

    /// <summary>
    /// Gets or sets the databases.
    /// </summary>
    [XmlArray("ExternalResources")]
    [XmlArrayItem("ExternalResource")]
    public ExternalResource[] ExternalResources { get; set; }

    /// <summary>
    /// Gets and external URL by its name.
    /// </summary>
    /// <param name="name">Name of the external URL.</param>
    /// <returns>The External URL instance, or an empty instance if nothing is found.</returns>
    public ExternalResource GetExternalResourceByName(string name)
    {
        var url = this.ExternalResources.FirstOrDefault(e => e.Name == name);

        if (url != null)
        {
            return url;
        }

        return new ExternalResource()
        {
            Name = "NAME_NOT_FOUND",
            Url = string.Empty,
        };
    }
}