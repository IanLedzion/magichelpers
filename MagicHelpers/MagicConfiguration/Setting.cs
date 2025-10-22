//-----------------------------------------------------------------------
// <copyright file="Setting.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Represents a setting.
/// </summary>
public class Setting
{
    /// <summary>
    /// Initialises a new instance of the <see cref="Setting"/> class.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="value">The value.</param>
    public Setting(string name, string value)
    {
        this.Name = name;
        this.Value = value;
    }

    /// <summary>
    /// Gets the setting's name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the setting's value.
    /// </summary>
    public string Value { get; private set; }
}