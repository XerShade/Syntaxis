using Syntaxis.Core.Enumerations;

namespace Syntaxis.Core.Hooks.Attributes;

/// <summary>
/// Declares the platform(s) that the decorated subscriber is supported on.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class HookPlatformAttribute(Platform platform) : Attribute
{
    /// <summary>
    /// Gets the platform(s) that the hook is supported on.
    /// </summary>
    public Platform Platform { get; } = platform;
}