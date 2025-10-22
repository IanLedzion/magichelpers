//-----------------------------------------------------------------------
// <copyright file="Helpers.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Collections.Generic;

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Provides helper methods.
/// </summary>
public static class Helpers
{
    /// <summary>
    /// Gets the magic.ini filename from a set of command line arguments.
    /// </summary>
    /// <param name="commandLineArguments">The command line arguments.</param>
    /// <returns>A file name for the magic.ini file.</returns>
    public static string GetMagicIniFilename(IEnumerable<string> commandLineArguments)
    {
        // Search for the INI switch
        foreach (var arg in commandLineArguments)
        {
            if (arg.Length > 5 && arg.Substring(0, 5) == @"/INI=")
            {
                var iniFileName = arg.Substring(5);
                return iniFileName;
            }
        }

        return null;
    }
}
