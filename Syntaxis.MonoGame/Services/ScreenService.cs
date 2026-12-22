using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;
using Syntaxis.Core.Hooks.Interfaces;
using Syntaxis.MonoGame.Hooks;
using Syntaxis.MonoGame.Screens.Attributes;
using Syntaxis.MonoGame.Screens.Interfaces;
using Syntaxis.MonoGame.Services.Interfaces;

namespace Syntaxis.MonoGame.Services;

public class ScreenService(IHookEngine hookEngine, Screen[] screens) : IScreenService
{
    protected virtual IHookEngine HookEngine { get; init; } = hookEngine;
    protected virtual Screen[] Screens { get; set; } = screens;
    protected virtual ScreenManager ScreenManager { get; set; } = default!;

    public void OnMonoGameConstructed(XnaGame game, GraphicsDeviceManager graphicsDeviceManager)
    {
        // Create the ScreenManager and attach it to the game object.
        this.ScreenManager = new();
        game.Components.Add(this.ScreenManager);

        // Invoke the hook to notify subscribers that the ScreenService has been constructed.
        this.HookEngine.Execute<IScrenServiceConstructedHook>(hook =>
            hook.OnScrenServiceConstructed(this));
    }

    public void OnMonoGameInitialize(GraphicsDevice graphicsDevice)
    {
        // Iterate over the screens and attach the service to them.
        foreach(IScreenServiceHelper screen in this.Screens.OfType<IScreenServiceHelper>())
        {
            // Attach the service to the screen.
            screen.AttachService(this);
        }

        // Now we want to get the default screen and set it as the active screen
        Screen defaultScreen = this.Screens.FirstOrDefault(screen =>
            screen is not null && Attribute.IsDefined(screen.GetType(), typeof(DefaultScreenAttribute)))
            ?? throw new InvalidOperationException("No default screen found.");

        // Set the default screen.
        this.ScreenManager.ShowScreen(defaultScreen);

        // Invoke the hook to notify subscribers that the ScreenService has been initialized.
        this.HookEngine.Execute<IScrenServiceInitializeHook>(hook =>
            hook.OnScrenServiceInitialize(this, defaultScreen));
    }

    public virtual void ChangeScreen<TScreen>() where TScreen : Screen
    {
        // If the ScreenManager is not enabled, we cannot change screens, so we return early.
        if (!this.ScreenManager.IsEnabled)
        { return; }

        // Find the target screen of type TScreen from the available screens.
        Screen targetScreen = this.Screens.FirstOrDefault(screen =>
            screen is not null && screen.GetType() == typeof(TScreen))
            ?? throw new InvalidOperationException($"No screen of type {typeof(TScreen).Name} found.");

        // Invoke the hook to notify subscribers that a screen change is being attempted.
        this.HookEngine.Execute<IScrenServiceChangeScreenHook>(hook =>
            hook.OnScrenServiceChangeScreen(this, targetScreen));

        // Disable the ScreenManager to prevent updates during the screen change process.
        this.ScreenManager.IsEnabled = false;

        // Check if the target screen is different from the currently active screen.
        if (this.ScreenManager.ActiveScreen != targetScreen)
        {
            // Change the active screen to the target screen.
            this.ScreenManager.ShowScreen(targetScreen);

            // Invoke the hook to notify subscribers that the screen change was successful.
            this.HookEngine.Execute<IScrenServiceChangeScreenSuccessHook>(hook =>
                hook.OnScrenServiceChangeScreenSuccess(this, targetScreen));
        }
        else
        {
            // Invoke the hook to notify subscribers that the screen change failed.
            this.HookEngine.Execute<IScrenServiceChangeScreenFailHook>(hook =>
                hook.OnScrenServiceChangeScreenFail(this, targetScreen));
        }

        // Re-enable the ScreenManager after the screen change process is complete.
        this.ScreenManager.IsEnabled = true;
    }
}