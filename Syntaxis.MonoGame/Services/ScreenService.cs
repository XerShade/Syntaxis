using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;
using Syntaxis.MonoGame.Screens.Attributes;
using Syntaxis.MonoGame.Screens.Interfaces;
using Syntaxis.MonoGame.Services.Interfaces;

namespace Syntaxis.MonoGame.Services;

public class ScreenService(Screen[] screens) : IScreenService
{
    protected virtual Screen[] Screens { get; set; } = screens;
    protected virtual ScreenManager ScreenManager { get; set; } = default!;
    protected float Lockout { get; set; } = 0f;

    public void OnMonoGameConstructed(XnaGame game, GraphicsDeviceManager graphicsDeviceManager)
    {
        // Create the ScreenManager and attach it to the game object.
        this.ScreenManager = new();
        game.Components.Add(this.ScreenManager);
    }

    public void OnMonoGameInitialize(GraphicsDevice graphicsDevice)
    {
        // Now we want to get the default screen and set it as the active screen
        Screen defaultScreen = this.Screens.FirstOrDefault(screen =>
            screen is not null && Attribute.IsDefined(screen.GetType(), typeof(DefaultScreenAttribute)))
            ?? throw new InvalidOperationException("No default screen found.");

        // Iterate over the screens and attach the service to them.
        foreach(IScreenServiceHelper screen in this.Screens.OfType<IScreenServiceHelper>())
        {
            // Attach the service to the screen.
            screen.AttachService(this);
        }

        // Set the default screen.
        this.ScreenManager.ShowScreen(defaultScreen);
    }

    public virtual void ChangeScreen<TScreen>() where TScreen : Screen
    {
        if (this.Lockout > 0f)
        { return; }

        Screen targetScreen = this.Screens.FirstOrDefault(screen =>
            screen is not null && screen.GetType() == typeof(TScreen))
            ?? throw new InvalidOperationException($"No screen of type {typeof(TScreen).Name} found.");

        if (this.ScreenManager.ActiveScreen != targetScreen)
        {
            this.ScreenManager.ShowScreen(targetScreen);
        }

        this.Lockout = 5f;
    }

    public void OnMonoGameUpdate(GameTime gameTime)
    {
        if (this.Lockout > 0f)
        {
            this.Lockout -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (this.Lockout < 0f)
            {
                this.Lockout = 0f;
            }
        }
    }
}