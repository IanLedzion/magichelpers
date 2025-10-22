// <copyright file="IOHelpers.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>

using System;
using System.IO;
using System.Text;

namespace Damara.MagicHelpers;

/// <summary>
/// Provides methods to simplify IO operations.
/// </summary>
public static class IOHelpers
{
    /// <summary>
    /// Generates a unique file name in the local temp directory.
    /// </summary>
    /// <param name="extension">The extension.</param>
    /// <param name="seed">The seed.</param>
    /// <returns>A fully qualified file name.</returns>
    public static string GenerateUniqueFileName(string extension, string seed)
    {
        // Clean the seed
        var seedBuilder = new StringBuilder(seed);

        string invalid = new string(Path.GetInvalidFileNameChars()) + " ";

        foreach (char c in invalid)
        {
            seedBuilder.Replace(c, '_');
        }

        // Generate a proposed file name
        string fileName = seedBuilder.ToString();
        if (fileName == string.Empty)
        {
            fileName = Guid.NewGuid().ToString();
        }

        string path = null;

        // Check that the file name does not exist, and if it does then append a sequence number
        for (int i = 0; i < 999999; i++)
        {
            path = Path.ChangeExtension(Path.Combine(Path.GetTempPath(), fileName + (i == 0 ? string.Empty : "_" + i.ToString())), extension);
            if (!File.Exists(path))
            {
                break;
            }
        }

        return path;
    }

    /// <summary>
    /// Generates a unique temporary file name.
    /// </summary>
    /// <param name="extension">The extension.</param>
    /// <returns>A unique temporary filename.</returns>
    public static string NewTempFilename(string extension)
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        if (string.IsNullOrWhiteSpace(extension))
        {
            return path;
        }

        return Path.ChangeExtension(path, extension);
    }
}
