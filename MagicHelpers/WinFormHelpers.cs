// <copyright file="WinFormHelpers.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>

using System;
using System.Windows.Forms;

namespace Damara.MagicHelpers;

/// <summary>
/// Provides helper methods for managing Windows Forms.
/// </summary>
public static class WinFormHelpers
{
    /// <summary>
    /// Gets the main form for a Windows handle.
    /// </summary>
    /// <param name="winHWND">The Windows handle.</param>
    /// <returns>A reference to the application's main form.</returns>
    public static Form GetMainForm(long winHWND)
    {
        var ptr = new IntPtr(winHWND);
        var form = (Form)Form.FromHandle(ptr);
        return form;
    }

    /// <summary>
    /// Shows a message box.
    /// </summary>
    /// <param name="handle">The Windows handle of the containing form.</param>
    /// <param name="message">The message.</param>
    /// <param name="title">The title.</param>
    /// <param name="arguments">The arguments.</param>
    /// <returns>The dialog box return value.</returns>
    public static int ShowMesageBox(long handle, string message, string title, int arguments)
    {
        var buttons = (MessageBoxButtons)GetEnumValues<MessageBoxButtons>(arguments);
        var icon = (MessageBoxIcon)GetEnumValues<MessageBoxIcon>(arguments);
        var defaultButton = (MessageBoxDefaultButton)GetEnumValues<MessageBoxDefaultButton>(arguments);

        var owner = Control.FromHandle(new IntPtr(handle));

        var ret = MessageBox.Show(owner, message, title, buttons, icon, defaultButton);

        return Convert.ToInt32(ret);
    }

    /// <summary>
    /// Returns an <see cref="int"/> containing the enum values applicable for an argument.
    /// </summary>
    /// <typeparam name="T">The type of the enum.</typeparam>
    /// <param name="arguments">The arguments.</param>
    /// <returns>A set of enum values.</returns>
    private static int GetEnumValues<T>(int arguments)
        where T : new()
    {
        int values = 0;

        foreach (int val in Enum.GetValues(typeof(T)))
        {
            if ((arguments & val) == val)
            {
                values |= val;
            }
        }

        return values;
    }
}
