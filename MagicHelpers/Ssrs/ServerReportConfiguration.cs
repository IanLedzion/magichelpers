// <copyright file="ServerReportConfiguration.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using Microsoft.Reporting.WinForms;

namespace Damara.MagicHelpers.Ssrs;

/// <summary>
/// Represents the configuration for a report to be run on the server.
/// </summary>
/// <seealso cref="Damara.MagicHelpers.Ssrs.ReportConfiguration" />
public class ServerReportConfiguration : ReportConfiguration
{
    /// <summary>
    /// Initialises a new instance of the <see cref="ServerReportConfiguration" /> class.
    /// </summary>
    /// <param name="reportServer">The report server.</param>
    /// <param name="reportName">Name of the report.</param>
    internal ServerReportConfiguration(ReportServerConnection reportServer, string reportName)
        : base(reportServer, reportName)
    {
    }

    /// <summary>
    /// Configures the server viewer.
    /// </summary>
    /// <param name="reportViewer">The report viewer.</param>
    public void ConfigureServerViewer(ReportViewer reportViewer)
    {
        reportViewer.ProcessingMode = ProcessingMode.Remote;

        reportViewer.ServerReport.ReportServerUrl = new Uri(this.ReportServer.ReportServerUrl);
        reportViewer.ServerReport.ReportPath = this.ReportServer.ReportFolder + "/" + this.ReportName;

        var parameters = new List<Microsoft.Reporting.WinForms.ReportParameter>();

        foreach (var parameter in this.Parameters)
        {
            parameters.Add(new Microsoft.Reporting.WinForms.ReportParameter(parameter.Name, parameter.Value));
        }

        reportViewer.ServerReport.SetParameters(parameters);
    }
}
