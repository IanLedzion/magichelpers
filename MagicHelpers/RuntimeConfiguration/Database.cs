//-----------------------------------------------------------------------
// <copyright file="Database.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Text;
using System.Xml.Serialization;

namespace Damara.MagicHelpers.RuntimeConfiguration;

/// <summary>
/// Represents a database connection in the application.
/// </summary>
public class Database
{
    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    [XmlAttribute]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the type of the database.
    /// </summary>
    [XmlAttribute]
    public string DatabaseType { get; set; }

    /// <summary>
    /// Gets or sets the DBMS.
    /// </summary>
    [XmlAttribute]
    public Dbms Dbms { get; set; }

    /// <summary>
    /// Gets or sets the name of the database.
    /// </summary>
    [XmlAttribute]
    public string DatabaseName { get; set; }

    /// <summary>
    /// Gets or sets the location.
    /// </summary>
    [XmlAttribute]
    public string Location { get; set; }

    /// <summary>
    /// Gets or sets the database server.
    /// </summary>
    [XmlAttribute]
    public string DatabaseServer { get; set; }

    /// <summary>
    /// Gets or sets the lock path.
    /// </summary>
    [XmlAttribute]
    public string LockPath { get; set; }

    /// <summary>
    /// Gets or sets database username.
    /// </summary>
    [XmlAttribute]
    public string UserName { get; set; }

    /// <summary>
    /// Gets or sets the user password.
    /// </summary>
    [XmlAttribute]
    public string UserPassword { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether magic locking is enabled.
    /// </summary>
    [XmlAttribute]
    public bool MagicLocking { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether table definitions chan be changed in studio mode.
    /// </summary>
    [XmlAttribute]
    public bool ChangeTableInStudio { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether table definitions should be checked.
    /// </summary>
    [XmlAttribute]
    public bool CheckDefinition { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether indexes should be checked.
    /// </summary>
    [XmlAttribute]
    public bool CheckIndex { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether file locking is enabled.
    /// </summary>
    public bool FileLocks { get; set; }

    /// <summary>
    /// Gets or sets the database information.
    /// </summary>
    [XmlAttribute]
    public string DatabaseInformation { get; set; }

    /// <summary>
    /// Gets or sets the hint.
    /// </summary>
    [XmlAttribute]
    public string Hint { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a table existence should be checked.
    /// </summary>
    [XmlAttribute]
    public bool CheckExistence { get; set; }

    /// <summary>
    /// Gets or sets the size of the array.
    /// </summary>
    [XmlAttribute]
    public int ArraySize { get; set; }

    /// <summary>
    /// Gets or sets the connect string.
    /// </summary>
    [XmlAttribute]
    public string ConnectString { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether AS400 server sort is enabled.
    /// </summary>
    [XmlAttribute]
    public bool As400ServerSort { get; set; }

    /// <summary>
    /// Gets or sets the ACS file.
    /// </summary>
    [XmlAttribute]
    public string AcsFile { get; set; }

    /// <summary>
    /// Gets the database configuration as a CSV setting.
    /// </summary>
    /// <param name="magicUserName">Current Magic username.</param>
    /// <returns>A CSV string containing all the settings for the current <see cref="Database"/> instance.</returns>
    public string GetCsvSetting(string magicUserName)
    {
        var settingValues = new string[20];

        // Populate settings

        // Position 0: DatabaseType
        settingValues[0] = this.DatabaseType;

        // Position 1: Dbms
        settingValues[1] = ((int)this.Dbms).ToString();

        // Position 2: DatabaseName
        settingValues[2] = this.DatabaseName;

        // Position 3: Location
        settingValues[3] = this.Location;

        // Position 4: DatabaseServer
        settingValues[4] = this.DatabaseServer;

        // Position 5: LockPath
        settingValues[5] = this.LockPath;

        // Position 6: UserName
        settingValues[6] = this.UserName;

        // Position 7: UserPassword
        settingValues[7] = this.UserPassword;

        // Position 8: MagicLocking
        settingValues[8] = this.MagicLocking ? "MagicRecordLock" : "NoMagicRecordLock";

        // Position 9: ChangeTableInStudio
        settingValues[9] = this.ChangeTableInStudio ? "ChangeFileInToolkit" : "DontChangeFileInToolkit";

        // Position 10: CheckDefinition
        settingValues[10] = this.CheckDefinition ? "CheckDefinition" : "NoCheckDefinition";

        // Position 11: CheckIndex
        settingValues[11] = this.CheckIndex ? "CheckKey" : "NoCheckKey";

        // Position 12: FileLocks
        settingValues[12] = this.FileLocks ? "FileLocks" : "NoFileLocks";

        // Position 13: DatabaseInformation
        settingValues[13] = this.DatabaseInformation;

        // Position 14: Hint
        settingValues[14] = this.Hint;

        // Position 15: CheckExistence
        settingValues[15] = this.CheckExistence ? "CheckExist" : "NoCheckExist";

        // Position 16: ArraySize
        settingValues[16] = this.ArraySize.ToString();

        // Position 17: ConnectString
        settingValues[17] = this.ConnectString;

        // Position 18: As400ServerSort
        settingValues[18] = this.As400ServerSort ? "AS400SrvrSort" : "NoAS400SrvrSort";

        // Position 19: AcsFile
        settingValues[19] = this.AcsFile;

        var csvBuilder = new StringBuilder();

        for (int i = 0; i < settingValues.Length; i++)
        {
            var settingValue = settingValues[i];
            var value = settingValue == null ? string.Empty : settingValue;
            value = value.Replace("{USERNAME}", magicUserName);

            if (i == 0)
            {
                csvBuilder.Append(value);
            }
            else
            {
                csvBuilder.Append("," + value);
            }
        }

        return csvBuilder.ToString();
    }

    /// <summary>
    /// Builds the ini put setting line.
    /// </summary>
    /// <param name="magicUserName">Current Magic username.</param>
    /// <returns>A string which can be directly used by the Magic INIPut() function.</returns>
    public string BuildIniPutSettingLine(string magicUserName)
    {
        var builder = new StringBuilder();
        builder.Append("[MAGIC_DATABASES]");
        builder.Append(this.Name);
        builder.Append("=");
        builder.Append(this.GetCsvSetting(magicUserName));
        return builder.ToString();
    }
}
