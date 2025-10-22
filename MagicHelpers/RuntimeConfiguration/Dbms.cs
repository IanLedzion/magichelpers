//-----------------------------------------------------------------------
// <copyright file="Dbms.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Xml.Serialization;

namespace Damara.MagicHelpers.RuntimeConfiguration;

/// <summary>
/// Enumerates supported DBMS types.
/// </summary>
public enum Dbms
{
    /// <summary>
    /// Oracle RDBMS.
    /// </summary>
    [XmlEnum]
    Oracle = 14,

    /// <summary>
    /// MS SQL Server.
    /// </summary>
    [XmlEnum]
    SqlServer = 21,
}
