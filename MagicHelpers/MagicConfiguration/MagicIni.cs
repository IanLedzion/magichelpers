//-----------------------------------------------------------------------
// <copyright file="MagicIni.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Represents a magic.ini file.
/// </summary>
public class MagicIni
{
    /// <summary>
    /// The DBMS settings dictionary.
    /// </summary>
    private readonly Dictionary<DbmsType, DbmsSetting> dbmsSettingsDictionary;

    /// <summary>
    /// The database settings dictionary.
    /// </summary>
    private readonly Dictionary<string, DatabaseSetting> databaseSettingsDictionary;

    /// <summary>
    /// Initialises a new instance of the <see cref="MagicIni"/> class.
    /// </summary>
    /// <param name="iniFileName">Full path to the  of the ini file.</param>
    /// <param name="engineDir">The engine directory.</param>
    /// <param name="workingDir">The working directory.</param>
    /// <param name="tempDir">The temporary directory.</param>
    public MagicIni(string iniFileName, string engineDir, string workingDir, string tempDir)
    {
        this.Sections = [];
        this.dbmsSettingsDictionary = [];
        this.databaseSettingsDictionary = [];

        if (Path.IsPathRooted(iniFileName))
        {
            this.IniFileName = iniFileName;
        }
        else
        {
            this.IniFileName = Path.Combine(Environment.CurrentDirectory, iniFileName);
        }

        this.EngineDir = engineDir;
        this.WorkingDir = workingDir;
        this.TempDir = tempDir;
    }

    /// <summary>
    /// Prevents a default instance of the <see cref="MagicIni"/> class from being created.
    /// </summary>
    private MagicIni()
    {
    }

    /// <summary>
    /// Gets the full path to the the ini file.
    /// </summary>
    public string IniFileName { get; private set; }

    /// <summary>
    /// Gets the engine directory.
    /// </summary>
    public string EngineDir { get; private set; }

    /// <summary>
    /// Gets the temporary directory.
    /// </summary>
    public string TempDir { get; private set; }

    /// <summary>
    /// Gets the working directory.
    /// </summary>
    public string WorkingDir { get; private set; }

    /// <summary>
    /// Gets the sections.
    /// </summary>
    public Dictionary<string, IniSection> Sections { get; private set; }

    /// <summary>
    /// Gets the DBMS settings section.
    /// </summary>
    public DbmsSetting[] DbmsSettings { get; private set; }

    /// <summary>
    /// Gets the database settings section.
    /// </summary>
    public DatabaseSetting[] DatabaseSettings { get; private set; }

    /// <summary>
    /// Reads the INI file and populates the instances' properties.
    /// </summary>
    public void Read()
    {
        this.Sections.Clear();

        // Line builder used to concatenate a setting which has been written over several lines
        var lineBuilder = new StringBuilder();

        // Pointer to the current section of the INI file
        IniSection currentSection = null;

        foreach (var line in File.ReadAllLines(this.IniFileName, Encoding.Default).Where(e => !string.IsNullOrWhiteSpace(e)).Select(e => e.Trim()))
        {
            // Ignore commented out lines
            if (line[0] == ';')
            {
                continue;
            }

            // Enterning a new section
            if (line[0] == '[')
            {
                var sectionName = line.Substring(1, line.Length - 2);
                currentSection = new IniSection() { Name = sectionName };
                this.Sections.Add(sectionName, currentSection);

                continue;
            }

            // Reading a setting
            if (line.Last() == '+')
            {
                // Line overflows to new line, append current line without the +
                lineBuilder.Append(line.Substring(0, line.Length - 1));
            }
            else
            {
                // End of setting or single line setting
                lineBuilder.Append(line);

                var settingLine = lineBuilder
                    .ToString()
                    .Replace(@"%EngineDir%", this.EngineDir)
                    .Replace(@"%WorkingDir%", this.WorkingDir)
                    .Replace(@"%TempDir%", this.TempDir);

                var inSettingName = true;
                var settingNameBuilder = new StringBuilder();
                var settingValueBuilder = new StringBuilder();

                // Iterate over the setting line
                foreach (var c in settingLine)
                {
                    // Perform action based on whether we are in the name or value part of the setting
                    if (inSettingName)
                    {
                        if (c == '=')
                        {
                            // Switching from the name to the value
                            inSettingName = false;
                        }
                        else
                        {
                            settingNameBuilder.Append(c);
                        }
                    }
                    else
                    {
                        settingValueBuilder.Append(c);
                    }
                }

                var settingName = settingNameBuilder.ToString().Trim();
                var settingValue = settingValueBuilder.ToString().Trim();
                currentSection.Settings.Add(settingName, new Setting(settingName, settingValue));

                lineBuilder = new StringBuilder();
            }
        }

        // Populate the DBMS Settings special section
        this.dbmsSettingsDictionary.Clear();
        foreach (var setting in this.Sections["MAGIC_DBMS"].Settings.Values)
        {
            var dbms = new DbmsSetting(setting);
            this.dbmsSettingsDictionary.Add(dbms.DbmsType, dbms);
        }

        this.DbmsSettings = [.. this.dbmsSettingsDictionary.Values];

        // Populate the Database Settings special section
        this.databaseSettingsDictionary.Clear();
        foreach (var setting in this.Sections["MAGIC_DATABASES"].Settings.Values)
        {
            var database = new DatabaseSetting(setting);
            this.databaseSettingsDictionary.Add(setting.Name, database);
        }

        this.DatabaseSettings = [.. this.databaseSettingsDictionary.Values];
    }

    /// <summary>
    /// Gets the database setting.
    /// </summary>
    /// <param name="databaseName">Name of the database.</param>
    /// <returns>A database setting.</returns>
    public DatabaseSetting GetDatabaseSetting(string databaseName)
    {
        return this.databaseSettingsDictionary[databaseName];
    }

    /// <summary>
    /// Gets a DBMS setting by type.
    /// </summary>
    /// <param name="dbmsType">Type of the DBMS.</param>
    /// <returns>A DBMS setting.</returns>
    public DbmsSetting GetDbmsSetting(DbmsType dbmsType)
    {
        return this.dbmsSettingsDictionary[dbmsType];
    }
}
