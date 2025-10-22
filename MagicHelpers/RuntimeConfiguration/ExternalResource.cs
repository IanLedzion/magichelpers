//-----------------------------------------------------------------------
// <copyright file="ExternalResource.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Xml.Serialization;

namespace Damara.MagicHelpers.RuntimeConfiguration;

/// <summary>
/// Represents an external URL connection in the application.
/// </summary>
public class ExternalResource
{
    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    [XmlAttribute]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the URL.
    /// </summary>
    [XmlAttribute]
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the optional document library for SharePoint URLs.
    /// </summary>
    [XmlAttribute]
    public string DocumentLibrary { get; set; }
}
