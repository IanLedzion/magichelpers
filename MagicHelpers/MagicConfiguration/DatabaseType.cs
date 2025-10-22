//-----------------------------------------------------------------------
// <copyright file="DatabaseType.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Defines a database type.
/// </summary>
public enum DatabaseType
{
    /// <summary>
    /// Database is a DBMS.
    /// </summary>
    Dbms = 1,

    /// <summary>
    /// Database is an XML file.
    /// </summary>
    XmlFile = 2,
}
