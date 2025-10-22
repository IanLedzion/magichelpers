// <copyright file="ReportDocumentType.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>

namespace Damara.MagicHelpers.Ssrs;

/// <summary>
///     Defines how the <see cref="ReportHelper"/> should return a report.
/// </summary>
public enum ReportDocumentType
{
    /// <summary>
    /// None means no type defined.
    /// </summary>
    None = 0,

    /// <summary>
    /// Online HTML for interactive viewing.
    /// </summary>
    OnlineHtml = 1,

    /// <summary>
    /// PDF output.
    /// </summary>
    Pdf = 2,

    /// <summary>
    /// Microsoft Excel workbook.
    /// </summary>
    Excel = 3,

    /// <summary>
    /// Comma-separated values.
    /// </summary>
    Csv = 4,

    /// <summary>
    /// Microsoft Word Document.
    /// </summary>
    Word = 5,

    /// <summary>
    /// Microsoft PowerPoint Document.
    /// </summary>
    PowerPoint = 6,
}
