using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Syntaxis.Core.Enumerations;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.Core.Hooks;

/// <summary>
/// Defines a hook engine that resolves and executes hooks.
/// </summary>
/// <param name="serviceProvider">The service provider used to resolve hooks and their dependencies.</param>
/// <param name="logger">The logger used to log hook execution errors.</param>
/// <param name="filters">A collection of filters used to determine if a hook subscriber is valid for the current engine state.</param>
public class HookEngine(IServiceProvider serviceProvider, ILogger<IHookEngine> logger, IEnumerable<IHookFilter> filters) : IHookEngine
{
    /// <summary>
    /// The service provider used to resolve hooks and their dependencies.
    /// </summary>
    protected virtual IServiceProvider ServiceProvider { get; } = serviceProvider;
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

        // Open a temporary startup scope to resolve dependencies safely.
        using IServiceScope scope = this.ServiceProvider.CreateScope();

        // Scan all assemblies currently loaded in the game process.
        // This finds every unique interface that inherits from IHookSubscriber.
        IEnumerable<Type> hookInterfaceTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsInterface && typeof(IHookSubscriber).IsAssignableFrom(type) && type != typeof(IHookSubscriber));

        // Resolve and cache all implementations registered for each hook interface.
        foreach (Type hookType in hookInterfaceTypes)
        {
            // Resolve all implementations of the hook interface.
            IEnumerable<object?> services = scope.ServiceProvider.GetServices(hookType);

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
        foreach(THook hook in hooks.Cast<THook>())
        {
            try
            {
                // Attempt to execute the action.
                action(hook);
            }
            catch(Exception ex)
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
        foreach (THook hook in hooks.Cast<THook>())
        {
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