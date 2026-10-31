using Autofac;
using Microsoft.Extensions.Logging;
using Syntaxis.Core.Enumerations;
using Syntaxis.Core.Hooks.Interfaces;
using System.Collections;

namespace Syntaxis.Core.Hooks;

/// <summary>
/// Defines a hook engine that resolves and executes hooks.
/// </summary>
/// <param name="scope">The service lifetime scope used to resolve hooks and their dependencies.</param>
/// <param name="logger">The logger used to log hook execution errors.</param>
/// <param name="filters">A collection of filters used to determine if a hook subscriber is valid for the current engine state.</param>
public class HookEngine(ILifetimeScope scope, ILogger<IHookEngine> logger, IEnumerable<IHookFilter> filters) : IHookEngine
{
    /// <summary>
    /// The service lifetime scope used to resolve hooks and their dependencies.
    /// </summary>
    protected virtual ILifetimeScope Scope { get; } = scope;
    /// <summary>
    /// The logger used to log hook execution errors.
    /// </summary>
    protected virtual ILogger<IHookEngine> Logger { get; } = logger;
    /// <summary>
    /// A collection of filters used to determine if a hook subscriber is valid for the current engine state.
    /// </summary>
    protected virtual IEnumerable<IHookFilter> Filters { get; } = filters;
    /// <summary>
    /// A dictionary mapping hook interfaces to their implementations.
    /// </summary>
    protected virtual Dictionary<Type, IHookSubscriber[]> Subscribers { get; } = [];

    /// <inheritdoc />
    public virtual IHookEngine InitializeHooks(Platform platform)
    {
        // Clear existing cache to prevent duplicates if re-initialized.
        this.Subscribers.Clear();

        // Scan all assemblies currently loaded in the game process.
        // This finds every unique interface that inherits from IHookSubscriber.
        // NOTE: We allow all assemblies to support third-party NuGet plugins, but filter out heavy system/framework DLLs.
        IEnumerable<Type?> hookInterfaceTypes = AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly =>
            {
                string? name = assembly.FullName;
                if (string.IsNullOrEmpty(name))
                {
                    return false;
                }

                // Skip core system, runtime, framework, and engine-level dependencies.
                return !name.StartsWith("System", StringComparison.OrdinalIgnoreCase) &&
                       !name.StartsWith("Microsoft", StringComparison.OrdinalIgnoreCase) &&
                       !name.StartsWith("mscorlib", StringComparison.OrdinalIgnoreCase) &&
                       !name.StartsWith("Netstandard", StringComparison.OrdinalIgnoreCase) &&
                       !name.StartsWith("MonoGame", StringComparison.OrdinalIgnoreCase) &&
                       !name.StartsWith("LiteNetLib", StringComparison.OrdinalIgnoreCase) &&
                       !name.StartsWith("Autofac", StringComparison.OrdinalIgnoreCase);
            })
            .SelectMany(assembly =>
            {
                try
                {
                    // Attempt to load all types in the assembly.
                    return assembly.GetTypes();
                }
                catch (System.Reflection.ReflectionTypeLoadException ex)
                {
                    // Safeguard: Third-party or unmanaged assemblies can occasionally throw type-load errors.
                    // Returning only the successfully loaded types prevents the whole engine from crashing.
                    return ex.Types.Where(t => t != null)!;
                }
            })
            .Where(type => type is not null && type.IsInterface && typeof(IHookSubscriber).IsAssignableFrom(type) && type != typeof(IHookSubscriber));

        // Resolve and cache all implementations registered for each hook interface.
        foreach (Type? hookType in hookInterfaceTypes)
        {
            // Resolve all implementations of the hook interface.
            Type enumerableType = typeof(IEnumerable<>).MakeGenericType(hookType ?? throw new InvalidOperationException("Hook type cannot be null."));

            // Cast to non-generic IEnumerable first to avoid InvalidCastException, then stream to object?
            if (this.Scope.Resolve(enumerableType) is not IEnumerable resolvedResult)
            {
                continue;
            }
            IEnumerable<object?> services = resolvedResult.Cast<object?>();

            // Filter out any invalid subscribers that do not implement the IHookSubscriber interface.
            List<IHookSubscriber> validSubscribers = [];

            // Iterate through each resolved service and check if it implements IHookSubscriber and other attributes.
            foreach (object? service in services)
            {
                // If the service is not an IHookSubscriber, skip it.
                if (service is not IHookSubscriber subscriber)
                {
                    continue;
                }

                // Iterate through each filter and check if the hook is valid for the current platform.
                bool isHookValid = true;
                foreach (IHookFilter filter in this.Filters)
                {
                    // Check if the hook is valid for the current platform.
                    if (!filter.IsValid(subscriber))
                    {
                        // If not valid, break out of the loop.
                        isHookValid = false;
                        break;
                    }
                }

                // If the hook is valid for the current platform, add it to the list.
                if (isHookValid)
                {
                    // Add the subscriber to the list.
                    validSubscribers.Add(subscriber);
                }
            }

            // Only add to the dictionary if there are actually active subscribers registered for this platform.
            if (validSubscribers.Count > 0)
            {
                this.Subscribers[hookType] = [.. validSubscribers];
            }
        }

        // Return the instance to allow method chaining.
        return this;
    }

    /// <inheritdoc />
    public virtual void Execute<THook>(Action<THook> action) where THook : IHookSubscriber
    {
        // If there are no subscribers registered, do nothing.
        if (!this.Subscribers.TryGetValue(typeof(THook), out IHookSubscriber[]? hooks))
        {
            return;
        }

        // Loop through each subscriber and execute the action.
        for (int i = 0; i < hooks.Length; i++)
        {
            THook hook = (THook)hooks[i];
            try
            {
                // Attempt to execute the action.
                action(hook);
            }
            catch (Exception ex)
            {
                // Log the exception and throw it to the caller.
                this.Logger.LogError(ex, "Failed to execute hook action for subscriber {HookType}.", hook.GetType().FullName);
                throw;
            }
        }
    }

    /// <inheritdoc />
    public virtual async Task ExecuteAsync<THook>(Func<THook, Task> action, CancellationToken cancellationToken) where THook : IHookSubscriber
    {
        // If there are no subscribers registered, do nothing.
        if (!this.Subscribers.TryGetValue(typeof(THook), out IHookSubscriber[]? hooks))
        {
            return;
        }

        // Loop through each subscriber and execute the action.
        for (int i = 0; i < hooks.Length; i++)
        {
            // Cooperatively honor cancellation tokens before invoking the next task block.
            cancellationToken.ThrowIfCancellationRequested();

            THook hook = (THook)hooks[i];
            try
            {
                // Attempt to execute the action.
                await action(hook);
            }
            catch (Exception ex)
            {
                // Log the exception and throw it to the caller.
                this.Logger.LogError(ex, "Failed to execute hook action for subscriber {HookType}.", hook.GetType().FullName);
                throw;
            }
        }
    }
}
