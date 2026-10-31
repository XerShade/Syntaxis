using Microsoft.Extensions.DependencyInjection;
using Syntaxis.Core.Enumerations;
using Syntaxis.Core.Hooks.Attributes;
using Syntaxis.Core.Hooks.Interfaces;
using System.Reflection;

namespace Syntaxis.Core.Hooks.Extensions;

/// <summary>
/// Provides extension methods for retrieving metadata from <see cref="IHookSubscriber"/> instances and implementation types.
/// </summary>
public static class HookAttributeExtensions
{
    #region IHookSubscriber Instance Extension Methods
    /// <summary>
    /// Gets the metadata name defined on the hook subscriber instance.
    /// </summary>
    /// <param name="hook">The hook subscriber instance.</param>
    /// <returns>The configured name from the attribute, or the type name if not specified.</returns>
    public static string GetHookName(this IHookSubscriber hook)
        => GetHookName(hook.GetType());

    /// <summary>
    /// Gets the metadata description defined on the hook subscriber instance.
    /// </summary>
    /// <param name="hook">The hook subscriber instance.</param>
    /// <returns>The configured description from the attribute, or a default fallback string.</returns>
    public static string GetHookDescription(this IHookSubscriber hook)
        => GetHookDescription(hook.GetType());

    /// <summary>
    /// Gets the targeted runtime platform restrictions assigned to the hook subscriber instance.
    /// </summary>
    /// <param name="hook">The hook subscriber instance.</param>
    /// <returns>The target platform required to execute this hook.</returns>
    public static Platform GetHookPlatform(this IHookSubscriber hook)
        => GetHookPlatform(hook.GetType());

    /// <summary>
    /// Gets the service lifetime assigned to the hook subscriber instance.
    /// </summary>
    /// <param name="hook">The hook subscriber instance.</param>
    /// <returns>The configured lifetime from the attribute, or singleton if not specified.</returns>
    public static ServiceLifetime GetHookLifetime(this IHookSubscriber hook)
        => GetHookLifetime(hook.GetType());

    /// <summary>
    /// Gets a collection of system dependency types required by the hook subscriber instance.
    /// </summary>
    /// <param name="hook">The hook subscriber instance.</param>
    /// <returns>A collection of required system types, or an empty collection if none exist.</returns>
    public static IReadOnlyCollection<Type> GetHookDependencies(this IHookSubscriber hook)
        => GetHookDependencies(hook.GetType());

    /// <summary>
    /// Determines whether the hook subscriber instance has any declared system dependencies.
    /// </summary>
    /// <param name="hook">The hook subscriber instance.</param>
    /// <returns><see langword="true"/> if dependencies are present; otherwise, <see langword="false"/>.</returns>
    public static bool HasHookDependencies(this IHookSubscriber hook)
        => HasHookDependencies(hook.GetType());
    #endregion

    #region Type Extension Methods
    /// <summary>
    /// Gets the metadata name defined on the specified hook implementation type.
    /// </summary>
    /// <param name="hookType">The type representing the hook subscriber implementation.</param>
    /// <returns>The configured name from the attribute, or the type name if not specified.</returns>
    public static string GetHookName(this Type hookType)
    {
        // Resolve the metadata attribute.
        HookNameAttribute? attribute = hookType.GetCustomAttribute<HookNameAttribute>();

        // If the attribute is null, use the type name.
        return attribute?.Name ?? hookType.Name;
    }

    /// <summary>
    /// Gets the metadata description defined on the specified hook implementation type.
    /// </summary>
    /// <param name="hookType">The type representing the hook subscriber implementation.</param>
    /// <returns>The configured description from the attribute, or a default fallback string.</returns>
    public static string GetHookDescription(this Type hookType)
    {
        // Resolve the metadata attribute.
        HookDescriptionAttribute? attribute = hookType.GetCustomAttribute<HookDescriptionAttribute>();

        // If the attribute is null, provide a default description.
        return attribute?.Description ?? "No description provided.";
    }

    /// <summary>
    /// Gets the targeted runtime platform restrictions assigned to the specified hook implementation type.
    /// </summary>
    /// <param name="hookType">The type representing the hook subscriber implementation.</param>
    /// <returns>The target platform required to execute this hook type.</returns>
    public static Platform GetHookPlatform(this Type hookType)
    {
        // Resolve the metadata attribute.
        HookPlatformAttribute? attribute = hookType.GetCustomAttribute<HookPlatformAttribute>();

        // If the attribute is null, return Platform.Any.
        return attribute?.Platform ?? Platform.Any;
    }

    /// <summary>
    /// Gets a collection of system dependency types required by the specified hook implementation type.
    /// </summary>
    /// <param name="hookType">The type representing the hook subscriber implementation.</param>
    /// <returns>A collection of required system types, or an empty collection if none exist.</returns>
    public static IReadOnlyCollection<Type> GetHookDependencies(this Type hookType)
    {
        // Resolve the metadata attribute.
        HookDependenciesAttribute? attribute = hookType.GetCustomAttribute<HookDependenciesAttribute>();

        // If the attribute is null, return an empty collection.
        return attribute?.Dependencies ?? [];
    }

    /// <summary>
    /// Gets the service lifetime assigned to the specified hook implementation type.
    /// </summary>
    /// <param name="hookType">The type representing the hook subscriber implementation.</param>
    /// <returns>The configured lifetime from the attribute, or singleton if not specified.</returns>
    public static ServiceLifetime GetHookLifetime(Type hookType)
    {
        // Resolve the metadata attribute.
        HookLifetimeAttribute? attribute = hookType.GetCustomAttribute<HookLifetimeAttribute>();

        // If the attribute is null, return singleton.
        return (attribute != null) ? attribute.Lifetime : ServiceLifetime.Singleton;
    }

    /// <summary>
    /// Determines whether the specified hook implementation type has any declared system dependencies.
    /// </summary>
    /// <param name="hookType">The type representing the hook subscriber implementation.</param>
    /// <returns><see langword="true"/> if dependencies are present; otherwise, <see langword="false"/>.</returns>
    public static bool HasHookDependencies(this Type hookType)
        => GetHookDependencies(hookType).Count != 0;
    #endregion
}
