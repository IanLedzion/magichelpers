//-----------------------------------------------------------------------
// <copyright file="FontDefinition.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.Drawing;

namespace Damara.MagicHelpers.MagicConfiguration;

/// <summary>
/// Represents a font.
/// </summary>
public class FontDefinition
{
    /// <summary>
    /// Initialises a new instance of the <see cref="FontDefinition"/> class.
    /// </summary>
    /// <param name="definitionLine">The definition line.</param>
    public FontDefinition(string definitionLine)
    {
        var lineItems = definitionLine.Split(',');

        this.Name = lineItems[0];

        var fontName = lineItems[1];
        var fontSize = Convert.ToSingle(lineItems[2]);

        FontStyle fontStyle = (int)FontStyle.Regular;

        if (lineItems.Length > 5)
        {
            for (int i = 5; i < lineItems.Length; i++)
            {
                var styleModifier = lineItems[i];
                switch (styleModifier)
                {
                    case "Bold":
                        fontStyle += (int)FontStyle.Bold;
                        break;

                    case "Italic":
                        fontStyle += (int)FontStyle.Italic;
                        break;

                    case "Strike":
                        fontStyle += (int)FontStyle.Strikeout;
                        break;

                    case "Underline":
                        fontStyle += (int)FontStyle.Underline;
                        break;

                    default:
                        break;
                }
            }
        }

        var font = new Font(fontName, fontSize, fontStyle);

        this.Font = font;
    }

    /// <summary>
    /// Gets the font.
    /// </summary>
    public Font Font { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; }
}
