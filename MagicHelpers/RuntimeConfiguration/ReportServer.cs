//-----------------------------------------------------------------------
// <copyright file="ReportServer.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Xml.Serialization;

namespace Damara.MagicHelpers.RuntimeConfiguration;

/// <summary>
/// Represents a SSRS report server configuration.
/// </summary>
public class ReportServer
{
    /// <summary>
    /// Gets or sets the URL of the report server.
    /// </summary>
    [XmlAttribute]
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the magic report folder.
    /// </summary>
    [XmlAttribute]
    public string MagicReportFolder { get; set; }
}
