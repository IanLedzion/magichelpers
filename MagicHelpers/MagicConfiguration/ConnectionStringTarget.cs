//-----------------------------------------------------------------------
// <copyright file="ConnectionStringTarget.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Enumerates possible targets for a connection string.
/// </summary>
public enum ConnectionStringTarget
{
    /// <summary>
    /// Target is the .NET framework built in provider.
    /// </summary>
    FrameworkProvider = 0,

    /// <summary>
    /// Target is the oracle unmanaged data access provider.
    /// </summary>
    OracleDataAccess = 1,

    /// <summary>
    /// Target is the oracle managed data access provider.
    /// </summary>
    OracleManagedDataAccess = 2,
}
