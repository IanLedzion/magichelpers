// <copyright file="ReportParameter.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>

namespace Damara.MagicHelpers.Ssrs;

/// <summary>
/// Report parameter define as name, value.
/// </summary>
public class ReportParameter
{
    /// <summary>
    /// Initialises a new instance of the <see cref="ReportParameter"/> class.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="value">The value.</param>
    public ReportParameter(string name, string value)
    {
        this.Name = name;
        this.Value = value;
    }

    /// <summary>
    /// Gets the name.
    /// </summary>
    /// <value>
    /// The name.
    /// </value>
    public string Name { get; private set; }

    /// <summary>
    /// Gets a URL encoded string representation of the value.
    /// </summary>
    public string Value { get; private set; }
}
