using Gum;
using Gum.Forms.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Syntaxis.MonoGame.Gum.Services.Interfaces;
using Syntaxis.MonoGame.Hooks;
using Button = Gum.Forms.Controls.Button;

namespace Syntaxis.MonoGame.Gum.Services;

/// <summary>
/// Top-level service that integrates the Gum UI framework into the MonoGame lifecycle
/// using engine hooks for initialization, frame updates, and rendering.
/// </summary>
public class SyntaxisGumService : ISyntaxisGumService, IMonoGameInitializeHook, IMonoGameUpdateHook, IMonoGameRenderHook
{
    /// <inheritdoc />
    /// <remarks>
    /// Defaults to <see cref="GumService.Default"/>, allowing consumers to override the 
    /// instance during initialization if a custom or isolated Gum context is needed.
    /// </remarks>
    public virtual GumService GumInstance { get; init; } = GumService.Default;

    /// <inheritdoc />
    /// <remarks>
    /// Initializes the Gum UI system, configures the root canvas dimensions to match 
    /// the game's viewport.
    /// </remarks>
    public void OnMonoGameInitialize(GraphicsDevice graphicsDevice)
    {
        // Bind Gum to the active MonoGame graphics device
        _ = this.GumInstance.Initialize(graphicsDevice);

        // Match Gum's coordinate space to the current screen/viewport resolution
        this.GumInstance.CanvasWidth = graphicsDevice.Viewport.Width;
        this.GumInstance.CanvasHeight = graphicsDevice.Viewport.Height;

        // --- Temporary Test UI Setup ---
        // Create a sample button and attach it directly to Gum's root container
        Button button = new();
        button.AddToRoot();
        button.X = 50;
        button.Y = 50;
        button.Text = "Hello MonoGame.Extended!";

        // Track clicks locally to verify UI input handling and event wiring
        int clickCount = 0;
        button.Click += (_, _) =>
        {
            clickCount++;
            button.Text = $"Clicked {clickCount} times";
        };
    }

    /// <inheritdoc />
    /// <remarks>
    /// Processes Gum UI input, layout recalculations, and state changes once per frame.
    /// </remarks>
    public void OnMonoGameUpdate(GameTime gameTime)
        => this.GumInstance.Update(gameTime);

    /// <inheritdoc />
    /// <remarks>
    /// Renders all active Gum UI elements to the screen during the draw phase.
    /// </remarks>
    public void OnMonoGameRender(GameTime gameTime)
        => this.GumInstance.Draw();
}
