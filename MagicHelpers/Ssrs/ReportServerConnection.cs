// <copyright file="ReportServerConnection.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>

using System;
using System.Net;

namespace Damara.MagicHelpers.Ssrs;

/// <summary>
/// Provides the hosting environment for running SSRS reports in Magic.
/// </summary>
public class ReportServerConnection
{
    /// <summary>
    /// Initialises a new instance of the <see cref="ReportServerConnection" /> class.
    /// </summary>
    /// <param name="reportServerUrl">The report server URL.</param>
    /// <param name="reportFolder">The report folder.</param>
    /// <exception cref="ArgumentNullException">
    /// reportServerUrl - Cannot instantiate an instance of the Report Client with a null server URL
    /// or
    /// reportFolder - Cannot instantiate an instance of the Report Client with a null report folder.
    /// </exception>
    /// <exception cref="ArgumentException">reportServerUrl - Cannot instantiate an instance of the Report Client with an invalid server URL.</exception>
    public ReportServerConnection(string reportServerUrl, string reportFolder)
    {
        if (reportServerUrl == null)
        {
            throw new ArgumentNullException("reportServerUrl", "Cannot instantiate an instance of the Report Client with a null server URL");
        }

        Uri testUri;
        if (!Uri.TryCreate(reportServerUrl, UriKind.Absolute, out testUri))
        {
            throw new ArgumentException("reportServerUrl", "Cannot instantiate an instance of the Report Client with an invalid server URL");
        }

        if (reportFolder == null)
        {
            throw new ArgumentNullException("reportFolder", "Cannot instantiate an instance of the Report Client with a null report folder");
        }

        this.ReportServerUrl = reportServerUrl;
        this.ReportFolder = reportFolder;
        this.Credentials = CredentialCache.DefaultNetworkCredentials;
    }

    /// <summary>
    /// Gets the report server URL.
    /// </summary>
    public string ReportServerUrl { get; private set; }

    /// <summary>
    /// Gets the report folder.
    /// </summary>
    public string ReportFolder { get; private set; }

    /// <summary>
    /// Gets the connection's credentials.
    /// </summary>
    public ICredentials Credentials { get; private set; }

    /// <summary>
    /// Creates a report proxy.
    /// </summary>
    /// <param name="reportName">Name of the report.</param>
    /// <returns>A report proxy.</returns>
    public ReportProxy CreateReportProxy(string reportName)
    {
        if (reportName == null)
        {
            throw new ArgumentNullException("reportName", "Cannot create a report proxy with a null report name");
        }

        if (string.IsNullOrWhiteSpace(reportName))
        {
            throw new ArgumentException("Cannot create a report proxy with an invalid report name", "reportName");
        }

        var proxy = new ReportProxy(this, reportName);

        return proxy;
    }

    /// <summary>
    /// Creates a server report configuration.
    /// </summary>
    /// <param name="reportName">Name of the report.</param>
    /// <returns>A server report configuration instance.</returns>
    public ServerReportConfiguration CreateServerReportConfiguration(string reportName)
    {
        if (reportName == null)
        {
            throw new ArgumentNullException("reportName", "Cannot create a report proxy with a null report name");
        }

        if (string.IsNullOrWhiteSpace(reportName))
        {
            throw new ArgumentException("Cannot create a report proxy with an invalid report name", "reportName");
        }

        var proxy = new ServerReportConfiguration(this, reportName);

        return proxy;
    }
}
