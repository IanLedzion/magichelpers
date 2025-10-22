//-----------------------------------------------------------------------
// <copyright file="IniSection.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Collections.Generic;

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Represents a magic.ini section.
/// </summary>
public class IniSection
{
    /// <summary>
    /// Initialises a new instance of the <see cref="IniSection"/> class.
    /// </summary>
    public IniSection()
    {
        this.Settings = [];
    }

    /// <summary>
    /// Gets the section name.
    /// </summary>
    public string Name { get; internal set; }

    /// <summary>
    /// Gets the settings.
    /// </summary>
    public Dictionary<string, Setting> Settings { get; private set; }
}