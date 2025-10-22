//-----------------------------------------------------------------------
// <copyright file="ColorSettings.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Flags enum for settings in a colour definition.
/// </summary>
[Flags]
public enum ColorSettings
{
    /// <summary>
    /// The colour background is transparent.
    /// </summary>
    Transparent = 1,

    /// <summary>
    /// The foreground colour source is a Windows colour.
    /// </summary>
    ForegroundWindows = 2,

    /// <summary>
    /// The background colour is a Windows colour.
    /// </summary>
    BackgroundWindows = 4,
}
