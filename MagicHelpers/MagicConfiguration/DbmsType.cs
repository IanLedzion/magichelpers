//-----------------------------------------------------------------------
// <copyright file="DbmsType.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Magic Supported DBMS.
/// </summary>
public enum DbmsType
{
    /// <summary>
    /// Btrieve file system.
    /// </summary>
    Btrieve = 1,

    /// <summary>
    /// Pervasive SQL.
    /// </summary>
    Pervasive = 2,

    /// <summary>
    /// MySQL RDBMS.
    /// </summary>
    MySQL = 4,

    /// <summary>
    /// DB2 for AS400.
    /// </summary>
    Db2AS400 = 7,

    /// <summary>
    /// Oracle RDB.
    /// </summary>
    Oracle = 14,

    /// <summary>
    /// AS400 ISAM.
    /// </summary>
    As400 = 17,

    /// <summary>
    /// IBM DB2.
    /// </summary>
    Db2 = 19,

    /// <summary>
    /// ODBC Connection.
    /// </summary>
    Odbc = 20,

    /// <summary>
    /// MS SQL Server.
    /// </summary>
    SqlServer = 21,

    /// <summary>
    /// Local memory tables.
    /// </summary>
    MemoryTables = 22,

    /// <summary>
    /// SQLite DB.
    /// </summary>
    SQLite = 10,
}
