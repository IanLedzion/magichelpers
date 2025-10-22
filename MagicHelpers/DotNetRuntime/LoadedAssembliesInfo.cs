// <copyright file="LoadedAssembliesInfo.cs" company="Ian Ledzion">
// Copyright (c) Ian Ledzion. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Damara.MagicHelpers.DotNetRuntime;

/// <summary>
/// Provides properties and methods for getting information on the assemblies loaded in the current AppDomain.
/// </summary>
public class LoadedAssembliesInfo
{
    /// <summary>
    /// The companies.
    /// </summary>
    private readonly Dictionary<string, AssemblyCompany> companies;

    /// <summary>
    /// The assemblies.
    /// </summary>
    private readonly List<AssemblyProperties> assemblies;

    /// <summary>
    /// Prevents a default instance of the <see cref="LoadedAssembliesInfo"/> class from being created.
    /// </summary>
    private LoadedAssembliesInfo()
    {
        this.companies = [];
        this.assemblies = [];
    }

    /// <summary>
    /// Gets an array of companies which have published assemblies.
    /// </summary>
    public AssemblyCompany[] Companies
    {
        get
        {
            return [.. this.companies.Values.OrderBy(e => e.Name)];
        }
    }

    /// <summary>
    /// Gets an array of assemblies.
    /// </summary>
    public AssemblyProperties[] Assemblies
    {
        get
        {
            return [.. this.assemblies.OrderBy(e => e.AssemblyCompany.Name).ThenBy(e => e.Title)];
        }
    }

    /// <summary>
    /// Gets the assemblies information.
    /// </summary>
    /// <returns>A <see cref="LoadedAssembliesInfo"/> instance.</returns>
    public static LoadedAssembliesInfo GetAssembliesInfo()
    {
        // Return instance
        var assembliesInfo = new LoadedAssembliesInfo();

        // Identifiers
        var idSequence = 0;

        // Get loaded assemblies
        var assemblies = AppDomain.CurrentDomain.GetAssemblies().Where(e => !e.IsDynamic);

        // Enumerate over assemblies
        foreach (var assy in assemblies)
        {
            // Get the company name
            string companyName = null;

            var assemblyCompanyAttribute = assy.GetCustomAttributes(typeof(AssemblyCompanyAttribute), false).OfType<AssemblyCompanyAttribute>().FirstOrDefault();

            // Company name
            if (assemblyCompanyAttribute == null || string.IsNullOrWhiteSpace(assemblyCompanyAttribute.Company))
            {
                companyName = "Unknown";
            }
            else
            {
                companyName = assemblyCompanyAttribute.Company;
            }

            // Create and add new company if needed
            if (!assembliesInfo.companies.TryGetValue(companyName, out var company))
            {
                company = new AssemblyCompany()
                {
                    Id = ++idSequence,
                    Name = companyName,
                };

                assembliesInfo.companies.Add(companyName, company);
            }

            // Get attributes
            var titleAttribute = assy.GetCustomAttribute<AssemblyTitleAttribute>();
            var descriptionAttribute = assy.GetCustomAttribute<AssemblyDescriptionAttribute>();
            var fileVersionAttribute = assy.GetCustomAttribute<AssemblyFileVersionAttribute>();

            // Get the assembly information
            var assemblyProps = new AssemblyProperties()
            {
                Id = ++idSequence,
                AssemblyCompany = company,
                Name = assy.FullName.Split(',')[0].Trim(),
                Title = titleAttribute == null ? string.Empty : titleAttribute.Title,
                Description = descriptionAttribute == null ? string.Empty : descriptionAttribute.Description,
                FullName = assy.FullName,
                FileVersion = fileVersionAttribute == null ? string.Empty : fileVersionAttribute.Version,
                Location = assy.Location,
                LastModifyDate = File.Exists(assy.Location) ? File.GetLastWriteTime(assy.Location) : default,
            };

            assembliesInfo.assemblies.Add(assemblyProps);
        }

        return assembliesInfo;
    }
}
