//-----------------------------------------------------------------------
// <copyright file="ColorDefinition.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.Drawing;
using System.Globalization;

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Represents a Magic colour definition line.
/// </summary>
public class ColorDefinition
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ColorDefinition"/> class.
    /// Initialises a new instance of the <see cref="ColorDefinition"/> class.
    /// </summary>
    /// <param name="definitionLine">The definition line.</param>
    public ColorDefinition(string definitionLine)
    {
        var definitionItems = definitionLine.Split(',');

        // Set the name
        this.Name = definitionItems[0];

        // Get settings
        var settings = (ColorSettings)Convert.ToInt32(definitionItems[3]);

        // Set the foreground colour
        if (settings.HasFlag(ColorSettings.ForegroundWindows))
        {
            this.ForegroundColorSource = ColorSource.Windows;
            this.ForegroundColor = BuildSystemColor(definitionItems[1]);
        }
        else
        {
            this.ForegroundColorSource = ColorSource.DefinitionFile;
            this.ForegroundColor = BuildArgb(definitionItems[1]);
        }

        // Set the background colour
        if (settings.HasFlag(ColorSettings.BackgroundWindows))
        {
            this.BackgroundColorSource = ColorSource.Windows;
            this.BackgroundColor = BuildSystemColor(definitionItems[2]);
        }
        else
        {
            this.BackgroundColorSource = ColorSource.DefinitionFile;
            this.BackgroundColor = BuildArgb(definitionItems[2]);
        }

        // Set transparency
        this.BackgroundTransparent = settings.HasFlag(ColorSettings.Transparent);
    }

    /// <summary>
    /// Prevents a default instance of the <see cref="ColorDefinition"/> class from being created.
    /// </summary>
    private ColorDefinition()
    {
    }

    /// <summary>
    /// Gets the colour of the background.
    /// </summary>
    public Color BackgroundColor { get; private set; }

    /// <summary>
    /// Gets the background colour source.
    /// </summary>
    public ColorSource BackgroundColorSource { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the background is transparent.
    /// </summary>
    /// <value>
    /// <c>true</c> if the background is transparent; otherwise, <c>false</c>.
    /// </value>
    public bool BackgroundTransparent { get; private set; }

    /// <summary>
    /// Gets the foreground colour.
    /// </summary>
    public Color ForegroundColor { get; private set; }

    /// <summary>
    /// Gets the foreground colour source.
    /// </summary>
    public ColorSource ForegroundColorSource { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Builds an ARGB colour from a Magic colour definition.
    /// </summary>
    /// <param name="colorDefinition">The colour definition.</param>
    /// <returns>A colour object.</returns>
    private static Color BuildArgb(string colorDefinition)
    {
        var alpha = 0xFF - int.Parse(colorDefinition.Substring(0, 2), NumberStyles.HexNumber);
        var red = int.Parse(colorDefinition.Substring(6, 2), NumberStyles.HexNumber);
        var green = int.Parse(colorDefinition.Substring(4, 2), NumberStyles.HexNumber);
        var blue = int.Parse(colorDefinition.Substring(2, 2), NumberStyles.HexNumber);
        return Color.FromArgb(alpha, red, green, blue);
    }

    /// <summary>
    /// Builds a system colour from a colour definition.
    /// </summary>
    /// <param name="colorDefinition">The colour definition.</param>
    /// <returns>A colour object.</returns>
    private static Color BuildSystemColor(string colorDefinition)
    {
        var value = 0xFF - int.Parse(colorDefinition.Substring(6, 2), NumberStyles.HexNumber);
        var windowsSource = (WindowColorSource)value;
        return windowsSource switch
        {
            WindowColorSource.Scrollbars => SystemColors.ScrollBar,
            WindowColorSource.Desktop => SystemColors.Desktop,
            WindowColorSource.ActiveTitleBar => SystemColors.ActiveCaption,
            WindowColorSource.InactiveTitleBar => SystemColors.InactiveCaption,
            WindowColorSource.MenuBar => SystemColors.MenuBar,
            WindowColorSource.WindowBackground => SystemColors.Window,
            WindowColorSource.WindowFrame => SystemColors.WindowFrame,
            WindowColorSource.MenuText => SystemColors.MenuText,
            WindowColorSource.WindowText => SystemColors.WindowText,
            WindowColorSource.ActiveTitleBarText => SystemColors.ActiveCaptionText,
            WindowColorSource.ActiveBorder => SystemColors.ActiveBorder,
            WindowColorSource.InactiveBorder => SystemColors.InactiveBorder,
            WindowColorSource.ApplicationWorkspace => SystemColors.AppWorkspace,
            WindowColorSource.Highlight => SystemColors.Highlight,
            WindowColorSource.HighlightText => SystemColors.HighlightText,
            WindowColorSource.ButtonFace => SystemColors.ButtonFace,
            WindowColorSource.ButtonShadow => SystemColors.ButtonShadow,
            WindowColorSource.DisabledText => SystemColors.GrayText,
            WindowColorSource.ButtonText => SystemColors.ControlText,
            WindowColorSource.InactiveTitleBarText => SystemColors.InactiveCaptionText,
            WindowColorSource.ButtonHighlight => SystemColors.ButtonHighlight,
            WindowColorSource.DarkShadow3D => SystemColors.ButtonShadow,
            WindowColorSource.LightColor3D => SystemColors.ControlLight,
            WindowColorSource.TooltipText => SystemColors.InfoText,
            WindowColorSource.TooltipBackground => SystemColors.Info,
            _ => default,
        };
    }
}
