//-----------------------------------------------------------------------
// <copyright file="DatabaseSetting.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.Data.Common;
using System.Linq;

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Represents a setting in the MAGIC_DATABASES section.
/// </summary>
public class DatabaseSetting
{
    /// <summary>
    /// Initialises a new instance of the <see cref="DatabaseSetting"/> class.
    /// </summary>
    /// <param name="setting">The setting.</param>
    public DatabaseSetting(Setting setting)
    {
        this.Name = setting.Name;
        this.StringSetting = setting.Value;

        var parameters = this.StringSetting.Split(',').Select(e => e.Trim()).ToArray();

        for (int i = 0; i < parameters.Length; i++)
        {
            var param = parameters[i];

            switch (i)
            {
                case 0:
                    switch (param)
                    {
                        case "DBMS":
                            this.DatabaseType = DatabaseType.Dbms;
                            break;

                        case "XML":
                            this.DatabaseType = DatabaseType.XmlFile;
                            break;

                        default:
                            break;
                    }

                    break;

                case 1:
                    this.Dbms = (DbmsType)Convert.ToInt32(param);
                    break;

                case 2:
                    this.DatabaseName = param;
                    break;

                case 3:
                    this.Location = param;
                    break;

                case 4:
                    this.DatabaseServer = param;
                    break;

                case 5:
                    this.LockPath = param;
                    break;

                case 6:
                    this.UserName = param;
                    break;

                case 7:
                    this.UserPassword = param;
                    break;

                case 8:
                    this.MagicLocking = param == "MagicRecordLock";
                    break;

                case 9:
                    this.ChangeTableInStudio = param != "DontChangeFileInToolkit";
                    break;

                case 10:
                    this.CheckDefinition = param != "NoCheckDefinition";
                    break;

                case 11:
                    this.CheckIndex = param != "NoCheckKey";
                    break;

                case 12:
                    this.FileLocks = param == "FileLocks";
                    break;

                case 13:
                    this.DatabaseInformation = param;
                    break;

                case 14:
                    this.Hint = param;
                    break;

                case 15:
                    this.CheckExistence = param != "NoCheckExist";
                    break;

                case 16:
                    this.ArraySize = string.IsNullOrWhiteSpace(param) ? 0 : Convert.ToInt32(param);
                    break;

                case 17:
                    this.ConnectString = param;
                    break;

                case 18:
                    this.As400ServerSort = param == "AS400SrvrSort";
                    break;

                case 19:
                    this.AcsFile = param;
                    break;

                default:
                    break;
            }
        }
    }

    /// <summary>
    /// Gets the ACS file.
    /// </summary>
    public string AcsFile { get; private set; }

    /// <summary>
    /// Gets the size of the array.
    /// </summary>
    public int ArraySize { get; private set; }

    /// <summary>
    /// Gets a value indicating whether AS400 server sort is enabled.
    /// </summary>
    public bool As400ServerSort { get; private set; }

    /// <summary>
    /// Gets a value indicating whether tables can be changed in the Studio.
    /// </summary>
    /// <value>
    /// <c>true</c> if tables can be changed in the Studio; otherwise, <c>false</c>.
    /// </value>
    public bool ChangeTableInStudio { get; private set; }

    /// <summary>
    /// Gets a value indicating whether definitions should be checked.
    /// </summary>
    /// <value>
    ///   <c>true</c> if definitions should be checked; otherwise, <c>false</c>.
    /// </value>
    public bool CheckDefinition { get; private set; }

    /// <summary>
    /// Gets a value indicating whether table existence should be checked.
    /// </summary>
    /// <value>
    ///   <c>true</c> if table existence should be checked; otherwise, <c>false</c>.
    /// </value>
    public bool CheckExistence { get; private set; }

    /// <summary>
    /// Gets a value indicating whether indexes should be checked.
    /// </summary>
    /// <value>
    ///   <c>true</c> if indexes should be checked; otherwise, <c>false</c>.
    /// </value>
    public bool CheckIndex { get; private set; }

    /// <summary>
    /// Gets the connect string.
    /// </summary>
    public string ConnectString { get; private set; }

    /// <summary>
    /// Gets the database information.
    /// </summary>
    public string DatabaseInformation { get; private set; }

    /// <summary>
    /// Gets the name of the database.
    /// </summary>
    public string DatabaseName { get; private set; }

    /// <summary>
    /// Gets the database server.
    /// </summary>
    public string DatabaseServer { get; private set; }

    /// <summary>
    /// Gets the type of the database.
    /// </summary>
    public DatabaseType DatabaseType { get; private set; }

    /// <summary>
    /// Gets the DBMS.
    /// </summary>
    public DbmsType Dbms { get; private set; }

    /// <summary>
    /// Gets or sets a value indicating whether file locking is enabled.
    /// </summary>
    public bool FileLocks { get; set; }

    /// <summary>
    /// Gets the hint.
    /// </summary>
    public string Hint { get; private set; }

    /// <summary>
    /// Gets the location.
    /// </summary>
    public string Location { get; private set; }

    /// <summary>
    /// Gets the lock path.
    /// </summary>
    public string LockPath { get; private set; }

    /// <summary>
    /// Gets a value indicating whether Magic locking is enabled.
    /// </summary>
    public bool MagicLocking { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the string setting.
    /// </summary>
    public string StringSetting { get; private set; }

    /// <summary>
    /// Gets the name of the user.
    /// </summary>
    public string UserName { get; private set; }

    /// <summary>
    /// Gets the user password.
    /// </summary>
    public string UserPassword { get; private set; }

    /// <summary>
    /// Builds a connection string based on the database settings.
    /// </summary>
    /// <param name="targetProvider">The target provider.</param>
    /// <returns>
    /// A connection string.
    /// </returns>
    public string BuildConnectionString(ConnectionStringTarget targetProvider)
    {
        switch (this.Dbms)
        {
            case DbmsType.Oracle:
                return this.BuildOracleManagedDataAccessConnectionString(targetProvider);

            case DbmsType.SqlServer:
                return this.BuildSqlServerConnectionString(targetProvider);

            default:
                return string.Empty;
        }
    }

    /// <summary>
    /// Builds an Oracle connection string.
    /// </summary>
    /// <param name="targetProvider">The target provider.</param>
    /// <returns>An Oracle-specific connection string.</returns>
    private string BuildOracleManagedDataAccessConnectionString(ConnectionStringTarget targetProvider)
    {
        var builder = new DbConnectionStringBuilder
        {
            { "Data Source", this.ConnectString }
        };

        switch (targetProvider)
        {
            case ConnectionStringTarget.FrameworkProvider:
                if (this.UserName == "/")
                {
                    builder.Add("Integrated Security", "yes");
                }
                else
                {
                    builder.Add("Integrated Security", "no");
                    builder.Add("User Id", this.UserName);
                    builder.Add("Password", this.UserPassword);
                }

                break;

            case ConnectionStringTarget.OracleDataAccess:
                if (this.UserName == "/")
                {
                    builder.Add("User Id", this.UserName);
                }
                else
                {
                    builder.Add("User Id", this.UserName);
                    builder.Add("Password", this.UserPassword);
                }

                break;

            case ConnectionStringTarget.OracleManagedDataAccess:
                builder.Add("User Id", this.UserName);
                if (this.UserName != "/")
                {
                    builder.Add("Password", this.UserPassword);
                }

                break;

            default:
                throw new NotSupportedException(string.Format("Target provider {0} is not supported", targetProvider));
        }

        return builder.ConnectionString;
    }

    /// <summary>
    /// Builds SQL Server connection string.
    /// </summary>
    /// <param name="targetProvider">The target provider.</param>
    /// <returns>An Oracle-specific connection string.</returns>
    private string BuildSqlServerConnectionString(ConnectionStringTarget targetProvider)
    {
        if (targetProvider != ConnectionStringTarget.FrameworkProvider)
        {
            throw new NotSupportedException("Only the Framework Provider can be used as a target provider for a SQL Server database");
        }

        var builder = new DbConnectionStringBuilder
        {
            { "Server", this.DatabaseServer },
            { "Database", this.DatabaseName }
        };

        if (string.IsNullOrWhiteSpace(this.UserName))
        {
            builder.Add("Trusted_Connection", true);
        }
        else
        {
            builder.Add("User Id", this.UserName);
            builder.Add("Password", this.UserPassword);
        }

        return builder.ConnectionString;
    }
}
