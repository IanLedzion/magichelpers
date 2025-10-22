//-----------------------------------------------------------------------
// <copyright file="MagicConfiguration.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Provides properties and methods to expose the Magic configuration as objects.
/// </summary>
public class MagicConfiguration
{
    /// <summary>
    /// Initialises a new instance of the <see cref="MagicConfiguration"/> class.
    /// </summary>
    /// <param name="iniFileName">Full path to the  of the ini file.</param>
    /// <param name="engineDir">The engine directory.</param>
    /// <param name="workingDir">The working directory.</param>
    /// <param name="tempDir">The temporary directory.</param>
    public MagicConfiguration(string iniFileName, string engineDir, string workingDir, string tempDir)
    {
        this.IniFileName = iniFileName;
        this.EngineDir = engineDir;
        this.WorkingDir = workingDir;
        this.TempDir = tempDir;

        this.MagicIni = new MagicIni(iniFileName, engineDir, workingDir, tempDir);
    }

    /// <summary>
    /// Gets the engine directory.
    /// </summary>
    public string EngineDir { get; private set; }

    /// <summary>
    /// Gets the full path to the the ini file.
    /// </summary>
    public string IniFileName { get; private set; }

    /// <summary>
    /// Gets the magic.ini.
    /// </summary>
    public MagicIni MagicIni { get; private set; }

    /// <summary>
    /// Gets the runtime colour repository.
    /// </summary>
    public ColorRepository RuntimeColorRepository { get; private set; }

    /// <summary>
    /// Gets the runtime font repository.
    /// </summary>
    public FontRepository RuntimeFontRepository { get; private set; }

    /// <summary>
    /// Gets the temporary directory.
    /// </summary>
    public string TempDir { get; private set; }

    /// <summary>
    /// Gets the working directory.
    /// </summary>
    public string WorkingDir { get; private set; }

    /// <summary>
    /// Refreshes this instance.
    /// </summary>
    public void Refresh()
    {
        // Read the magic.ini file
        this.MagicIni.Read();

        // Set the colour repository
        var colourDefFile = this.MagicIni.Sections["MAGIC_ENV"].Settings["RuntimeApplicationColorDefinitionFile"].Value;
        var runtimeColourRepository = new ColorRepository(colourDefFile);
        runtimeColourRepository.Refresh();
        this.RuntimeColorRepository = runtimeColourRepository;

        // Read the font file
        var fontDefFile = this.MagicIni.Sections["MAGIC_ENV"].Settings["RuntimeApplicationFontDefinitionFile"].Value;
        var runtimeFontRepository = new FontRepository(fontDefFile);
        runtimeFontRepository.Refresh();
        this.RuntimeFontRepository = runtimeFontRepository;
    }
}
