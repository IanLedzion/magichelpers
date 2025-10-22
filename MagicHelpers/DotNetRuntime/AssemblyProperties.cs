// <copyright file="AssemblyProperties.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>

using System;

namespace Damara.MagicHelpers.DotNetRuntime;

/// <summary>
/// Provides properties to describe an assembly.
/// </summary>
public class AssemblyProperties
{
    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the assembly company.
    /// </summary>
    public AssemblyCompany AssemblyCompany { get; set; }

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the title.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets the full name.
    /// </summary>
    public string FullName { get; set; }

    /// <summary>
    /// Gets or sets the file version.
    /// </summary>
    public string FileVersion { get; set; }

    /// <summary>
    /// Gets or sets the location.
    /// </summary>
    public string Location { get; set; }

    /// <summary>
    /// Gets or sets the last modify date.
    /// </summary>
    public DateTime LastModifyDate { get; set; }
}
