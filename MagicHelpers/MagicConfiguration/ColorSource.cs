//-----------------------------------------------------------------------
// <copyright file="ColorSource.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Defines the source type for a colour.
/// </summary>
public enum ColorSource
{
    /// <summary>
    /// Colour comes from the definition file.
    /// </summary>
    DefinitionFile = 1,

    /// <summary>
    /// Colour comes from Windows.
    /// </summary>
    Windows = 2,
}
