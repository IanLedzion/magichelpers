//-----------------------------------------------------------------------
// <copyright file="FontRepository.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Collections.Generic;
using System.IO;

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Represents one of the 3 Magic font repositories.
/// </summary>
public class FontRepository
{
    /// <summary>
    /// Initialises a new instance of the <see cref="FontRepository"/> class.
    /// </summary>
    /// <param name="definitionFile">The definition file.</param>
    public FontRepository(string definitionFile)
    {
        this.DefinitionFile = definitionFile;
    }

    /// <summary>
    /// Gets the definition file.
    /// </summary>
    public string DefinitionFile { get; private set; }

    /// <summary>
    /// Gets the font definitions.
    /// </summary>
    public FontDefinition[] FontDefinitions { get; private set; }

    /// <summary>
    /// Refreshes this instance.
    /// </summary>
    public void Refresh()
    {
        var definitions = new List<FontDefinition>();

        foreach (var line in File.ReadAllLines(this.DefinitionFile))
        {
            var definition = new FontDefinition(line);
            definitions.Add(definition);
        }

        this.FontDefinitions = [.. definitions];
    }
}
