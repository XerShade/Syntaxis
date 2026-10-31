using Syntaxis.Core.Enumerations;

namespace Syntaxis.Core.Hooks.Interfaces;

/// <summary>
/// Defines a contract for a hook engine that resolves and executes hooks.
/// </summary>
public interface IHookEngine
{
    /// <summary>
    /// Executes the specified hooks using the specified action.
    /// </summary>
    /// <typeparam name="THook">The hook types to execute.</typeparam>
    /// <param name="action">The action to perform with the hooks.</param>
    void Execute<THook>(Action<THook> action) where THook : IHookSubscriber;
    /// <summary>
    /// Excecutes the specified hooks using the specified action asynchronously.
    /// </summary>
    /// <typeparam name="THook">The hook types to execute.</typeparam>
    /// <param name="action">The action to perform with the hooks.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The task object representing the asynchronous operation.</returns>
    Task ExecuteAsync<THook>(Func<THook, Task> action, CancellationToken cancellationToken) where THook : IHookSubscriber;
    /// <summary>
    /// Resolves and caches all hooks registered by the engine's service provider.
    /// </summary>
    /// <param name="platform">The platform to resolve hooks for.</param>
    /// <returns>The instance to allow method chaining.</returns>
    IHookEngine InitializeHooks(Platform platform);
}