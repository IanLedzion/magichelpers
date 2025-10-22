//-----------------------------------------------------------------------
// <copyright file="ColorRepository.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Collections.Generic;
using System.IO;

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Represents one of the 3 Magic colour repositories.
/// </summary>
public class ColorRepository
{
    /// <summary>
    /// Initialises a new instance of the <see cref="ColorRepository"/> class.
    /// </summary>
    /// <param name="definitionFile">The definition file.</param>
    public ColorRepository(string definitionFile)
    {
        this.DefinitionFile = definitionFile;
    }

    /// <summary>
    /// Gets the definition file.
    /// </summary>
    public string DefinitionFile { get; private set; }

    /// <summary>
    /// Gets the colour definitions.
    /// </summary>
    public ColorDefinition[] ColorDefinitions { get; private set; }

    /// <summary>
    /// Refreshes this instance.
    /// </summary>
    public void Refresh()
    {
        var definitions = new List<ColorDefinition>();

        foreach (var line in File.ReadAllLines(this.DefinitionFile))
        {
            var definition = new ColorDefinition(line);
            definitions.Add(definition);
        }

        this.ColorDefinitions = [.. definitions];
    }
}
