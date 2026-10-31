namespace Syntaxis.Core.Hooks.Interfaces;

/// <summary>
/// Defines a contract for a hook filter that evaluates if a subscriber instance is valid for the current engine state.
/// </summary>
public interface IHookFilter
{
    /// <summary>
    /// Evaluates if a subscriber instance is valid for the current engine state.
    /// </summary>
    bool IsValid(IHookSubscriber subscriber);
}