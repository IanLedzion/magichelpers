//-----------------------------------------------------------------------
// <copyright file="DbmsSetting.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.Linq;

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Represents a DBMS specific setting.
/// </summary>
public class DbmsSetting
{
    /// <summary>
    /// Initialises a new instance of the <see cref="DbmsSetting" /> class.
    /// </summary>
    /// <param name="setting">The setting.</param>
    public DbmsSetting(Setting setting)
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
                    this.Id = Convert.ToInt32(param);
                    break;

                case 2:
                    this.FloatDefaultPicture = param;
                    break;

                default:
                    break;
            }
        }

        this.DbmsType = (DbmsType)this.Id;
    }

    /// <summary>
    /// Gets the type of the DBMS.
    /// </summary>
    public DbmsType DbmsType { get; private set; }

    /// <summary>
    /// Gets the float default picture.
    /// </summary>
    public string FloatDefaultPicture { get; private set; }

    /// <summary>
    /// Gets the identifier.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the string setting.
    /// </summary>
    public string StringSetting { get; private set; }
}