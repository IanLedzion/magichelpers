// <copyright file="ReportProxy.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>

using System;
using System.Net;
using System.Threading.Tasks;

namespace Damara.MagicHelpers.Ssrs;

/// <summary>
/// Represents a proxy for a report which can be executed and downloaded.
/// </summary>
public class ReportProxy : ReportConfiguration
{
    /// <summary>
    /// Initialises a new instance of the <see cref="ReportProxy" /> class.
    /// </summary>
    /// <param name="reportServer">The report server.</param>
    /// <param name="reportName">Name of the report.</param>
    internal ReportProxy(ReportServerConnection reportServer, string reportName)
        : base(reportServer, reportName)
    {
    }

    /// <summary>
    /// Declares the event signature for handling when a report has been downloaded.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="args">The <see cref="EventArgs"/> instance containing the event data.</param>
    public delegate void ReportDownloadedHandler(object sender, EventArgs args);

    /// <summary>
    /// Occurs when the report has been downloaded.
    /// </summary>
    public event ReportDownloadedHandler ReportDownloaded;

    /// <summary>
    /// Downloads the report.
    /// </summary>
    /// <param name="destinationFile">The destination file.</param>
    public void DownloadReport(string destinationFile)
    {
        string reportUrl = this.BuildReportRequestUrl();

        using (var client = new WebClient())
        {
            client.Credentials = this.ReportServer.Credentials;
            client.DownloadFile(reportUrl, destinationFile);
        }
    }

    /// <summary>
    /// Downloads the report asynchronously.
    /// </summary>
    /// <param name="destinationFile">The destination file.</param>
    public void DownloadReportAsync(string destinationFile)
    {
        Task.Run(() => this.DownloadReport(destinationFile));
    }

    /// <summary>
    /// Called when the report has been downloaded.
    /// </summary>
    private void OnReportDownloaded()
    {
        this.ReportDownloaded?.Invoke(this, new EventArgs());
    }
}
