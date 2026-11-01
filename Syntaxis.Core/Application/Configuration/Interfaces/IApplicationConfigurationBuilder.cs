using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Syntaxis.Core.Application.Configuration.Interfaces;

/// <summary>
/// Defines an abstraction contract for an application configuration builder.
/// </summary>
public interface IApplicationConfigurationBuilder
{
    /// <summary>
    /// Gets or sets a value indicating whether to use user secrets.
    /// </summary>
    bool UseUserSecrets { get; set; }
    /// <summary>
    /// Gets or sets a value indicating whether to use environment variables.
    /// </summary>
    bool UseEnvironmentVariables { get; set; }

    /// <summary>
    /// Adds command line arguments to the configuration builder.
    /// </summary>
    /// <param name="args">The command line arguments.</param>
    /// <returns>The <see cref="IApplicationConfigurationBuilder"/> instance for method chaining.</returns>
    IApplicationConfigurationBuilder AddCommandLine(string[] args);
    /// <summary>
    /// Adds a configuration source to the configuration builder.
    /// </summary>
    /// <param name="source">The configuration source to add.</param>
    /// <returns>The <see cref="IApplicationConfigurationBuilder"/> instance for method chaining.</returns>
    IApplicationConfigurationBuilder AddConfigurationSource(ApplicationConfigurationSource source);
    /// <summary>
    /// Adds a new configuration source to the configuration builder.
    /// </summary>
    /// <param name="path">The path to the configuration file.</param>
    /// <param name="optional">Indicates whether the configuration file is optional.</param>
    /// <param name="reloadOnChange">Indicates whether to reload the configuration file when it changes.</param>
    /// <returns>The <see cref="IApplicationConfigurationBuilder"/> instance for method chaining.</returns>
    IApplicationConfigurationBuilder AddConfigurationSource(string path, bool optional = true, bool reloadOnChange = true);
    /// <summary>
    /// Builds an <see cref="IConfigurationRoot"/> instance from the configuration builder.
    /// </summary>
    /// <returns>The <see cref="IApplicationConfigurationBuilder"/> instance for method chaining.</returns>
    IConfigurationRoot Build();
    /// <summary>
    /// Removes the configuration source from the configuration builder.
    /// </summary>
    /// <param name="source"></param>
    /// <returns>The <see cref="IApplicationConfigurationBuilder"/> instance for method chaining.</returns>
    IApplicationConfigurationBuilder RemoveConfigurationSource(ApplicationConfigurationSource source);
    /// <summary>
    /// Removes the configuration source with the specified path from the configuration builder.
    /// </summary>
    /// <param name="path">The path to the configuration file.</param>
    /// <returns>The <see cref="IApplicationConfigurationBuilder"/> instance for method chaining.</returns>
    IApplicationConfigurationBuilder RemoveConfigurationSource(string path);
}