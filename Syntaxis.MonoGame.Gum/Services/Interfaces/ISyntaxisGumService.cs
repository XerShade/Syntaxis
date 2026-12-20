using Gum;

namespace Syntaxis.MonoGame.Gum.Services.Interfaces;

/// <summary>
/// Defines the contract for the top-level Gum UI service responsible for managing
/// the underlying <see cref="GumService"/> instance within the game engine.
/// </summary>
public interface ISyntaxisGumService
{
    /// <summary>
    /// Gets the core <see cref="GumService"/> instance used to manage 
    /// UI layouts, updates, and rendering.
    /// </summary>
    GumService GumInstance { get; init; }
}
