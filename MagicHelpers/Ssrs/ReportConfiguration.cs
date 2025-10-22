// <copyright file="ReportConfiguration.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace Damara.MagicHelpers.Ssrs;

/// <summary>
/// Represents a proxy for a report on the server.
/// </summary>
public abstract class ReportConfiguration
{
    /// <summary>
    /// Gets or sets a enumerable collection of parameters.
    /// </summary>
    private readonly List<ReportParameter> parameters;

    /// <summary>
    /// Initialises a new instance of the <see cref="ReportConfiguration" /> class.
    /// </summary>
    /// <param name="reportServer">The report server.</param>
    /// <param name="reportName">Name of the report.</param>
    protected ReportConfiguration(ReportServerConnection reportServer, string reportName)
    {
        this.parameters = [];

        this.ReportServer = reportServer;
        this.ReportName = reportName;
    }

    /// <summary>
    /// Gets the report server.
    /// </summary>
    public ReportServerConnection ReportServer { get; private set; }

    /// <summary>
    /// Gets the name of the report.
    /// </summary>
    public string ReportName { get; private set; }

    /// <summary>
    /// Gets an array of parameters.
    /// </summary>
    public ReportParameter[] Parameters
    {
        get
        {
            return [.. this.parameters];
        }
    }

    /// <summary>
    /// Gets the type of the document.
    /// </summary>
    public ReportDocumentType DocumentType { get; private set; }

    /// <summary>
    /// Gets the URL encoded name of the report.
    /// </summary>
    /// <returns>A URL encoded report name.</returns>
    public string GetEncodedReportName()
    {
        return HttpUtility.UrlEncode(this.ReportName);
    }

    /// <summary>
    /// Adds a string parameter to the report configuration.
    /// </summary>
    /// <param name="parameterName">Name of the parameter.</param>
    /// <param name="parameterValue">The parameter value.</param>
    public void AddStringParameter(string parameterName, string parameterValue)
    {
        this.parameters.Add(new ReportParameter(parameterName, parameterValue));
    }

    /// <summary>
    /// Adds a boolean parameter to the report configuration.
    /// </summary>
    /// <param name="parameterName">Name of the parameter.</param>
    /// <param name="parameterValue">The parameter value.</param>
    public void AddBooleanParameter(string parameterName, bool parameterValue)
    {
        this.parameters.Add(new ReportParameter(parameterName, parameterValue.ToString()));
    }

    /// <summary>
    /// Adds a DateTime parameter to the report configuration.
    /// </summary>
    /// <param name="parameterName">Name of the parameter.</param>
    /// <param name="parameterValue">The parameter value.</param>
    public void AddDateTimeParameter(string parameterName, DateTime parameterValue)
    {
        this.parameters.Add(new ReportParameter(parameterName, parameterValue.ToString("s")));
    }

    /// <summary>
    /// Adds an integer parameter to the report configuration.
    /// </summary>
    /// <param name="parameterName">Name of the parameter.</param>
    /// <param name="parameterValue">The parameter value.</param>
    public void AddIntegerParameter(string parameterName, long parameterValue)
    {
        this.parameters.Add(new ReportParameter(parameterName, parameterValue.ToString()));
    }

    /// <summary>
    /// Adds a decimal parameter to the report configuration.
    /// </summary>
    /// <param name="parameterName">Name of the parameter.</param>
    /// <param name="parameterValue">The parameter value.</param>
    public void AddDecimalParameter(string parameterName, decimal parameterValue)
    {
        this.parameters.Add(new ReportParameter(parameterName, parameterValue.ToString()));
    }

    /// <summary>
    /// Updates the document type from a string value.
    /// </summary>
    /// <param name="documentTypeName">Name of the document type.</param>
    public void SetDocumentType(string documentTypeName)
    {
        try
        {
            this.DocumentType = (ReportDocumentType)Enum.Parse(typeof(ReportDocumentType), documentTypeName);
        }
        catch (Exception)
        {
            this.DocumentType = ReportDocumentType.None;
        }
    }

    /// <summary>
    /// Gets the URL encoded parameters.
    /// </summary>
    /// <returns>List of URL encoded parameters.</returns>
    public IEnumerable<string> GetUrlEncodedParameters()
    {
        var parameters = new List<string>();

        foreach (var parameter in this.Parameters)
        {
            parameters.Add(parameter.Name + "=" + HttpUtility.UrlEncode(parameter.Value));
        }

        return parameters;
    }

    /// <summary>
    /// Builds the report request URL.
    /// </summary>
    /// <returns>
    /// A string representing the report server URL.
    /// </returns>
    /// <exception cref="ArgumentException">Document type " + documentType.ToString() + " is not recognised. - documentType.</exception>
    /// <exception cref="System.ArgumentNullException">Report name cannot be empty or null.</exception>
    public string BuildReportRequestUrl()
    {
        var builder = new StringBuilder();
        builder.Append(this.ReportServer.ReportServerUrl);
        builder.Append("?");
        builder.Append(HttpUtility.UrlEncode(this.ReportServer.ReportFolder));
        builder.Append("/");
        builder.Append(HttpUtility.UrlEncode(this.ReportName));

        foreach (var parameter in this.GetUrlEncodedParameters())
        {
            builder.Append("&" + parameter);
        }

        switch (this.DocumentType)
        {
            case ReportDocumentType.OnlineHtml:
                builder.Append("&rs:Format=HTML4.0&rc:Parameters=false&rc:Toolbar=false");
                break;

            case ReportDocumentType.Pdf:
                builder.Append("&rs:Format=PDF");
                break;

            case ReportDocumentType.Excel:
                builder.Append("&rs:Format=EXCELOPENXML");
                break;

            case ReportDocumentType.Csv:
                builder.Append("&rs:Format=csv");
                break;

            case ReportDocumentType.Word:
                builder.Append("&rs:Format=WORDOPENXML");
                break;

            case ReportDocumentType.PowerPoint:
                builder.Append("&rs:Format=PPTX");
                break;

            default:
                throw new InvalidOperationException("Document type " + this.DocumentType.ToString() + " is not recognised.");
        }

        var url = builder.ToString();
        return url;
    }
}
