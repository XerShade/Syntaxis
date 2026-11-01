namespace Syntaxis.Core.Application.Configuration;

/// <summary>
/// Defines a record for an application configuration source.
/// </summary>
/// <param name="Path">The path to the configuration file.</param>
/// <param name="Optional">Indicates whether the configuration file is optional.</param>
/// <param name="ReloadOnChange">Indicates whether to reload the configuration file when it changes.</param>
public record ApplicationConfigurationSource(string Path, bool Optional = true, bool ReloadOnChange = true)
{
    /// <summary>
    /// The default folder path prefix for configuration files.
    /// </summary>
    public const string CONFIGURATION_PATH = "Assets/Configuration/";

    /// <summary>
    /// Gets or sets the path to the configuration file.
    /// </summary>
    public string Path { get; init; } = (CONFIGURATION_PATH + Path) ?? string.Empty;
    /// <summary>
    /// Gets or sets a value indicating whether the configuration file is optional.
    /// </summary>
    public bool Optional { get; init; } = Optional;
    /// <summary>
    /// Gets or sets a value indicating whether to reload the configuration file when it changes.
    /// </summary>
    public bool ReloadOnChange { get; init; } = ReloadOnChange;
}