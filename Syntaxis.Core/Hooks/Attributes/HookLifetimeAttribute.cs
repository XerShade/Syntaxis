using Microsoft.Extensions.DependencyInjection;

namespace Syntaxis.Core.Hooks.Attributes;

/// <summary>
/// Specifies the target DI lifecycle for a hook implementation when discovered by the engine.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class HookLifetimeAttribute(ServiceLifetime lifetime) : Attribute
{
    /// <summary>
    /// Gets the registered lifetime for the hook.
    /// </summary>
    public ServiceLifetime Lifetime { get; } = lifetime;
}