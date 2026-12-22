using Autofac.Features.Indexed;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;
using Syntaxis.Core.Hooks.Interfaces;
using Syntaxis.MonoGame.Hooks;
using Syntaxis.MonoGame.Screens.Attributes;
using Syntaxis.MonoGame.Screens.Interfaces;
using Syntaxis.MonoGame.Services.Interfaces;

namespace Syntaxis.MonoGame.Services;

public class ScreenService(IHookEngine hookEngine, IIndex<Type, Func<Screen>> screenFactories) : IScreenService
{
    protected virtual IHookEngine HookEngine { get; init; } = hookEngine;
    protected virtual IIndex<Type, Func<Screen>> ScreenFactories { get; init; } = screenFactories;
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

    protected virtual Screen ResolveScreen(Type key, string notFoundMessage)
    {
        // Attempt to retrieve the screen factory for the specified key.
        if (!this.ScreenFactories.TryGetValue(key, out Func<Screen>? factory))
        {
            // If no factory is found for the specified key, throw an exception with the provided message.
            throw new InvalidOperationException(notFoundMessage);
        }

        // Create a new instance of the screen using the factory.
        Screen targetScreen = factory();

        // If the resolved screen implements IScreenServiceHelper, attach this ScreenService instance to it.
        if (targetScreen is IScreenServiceHelper helper)
        {
            // Attach this ScreenService instance to the screen for further interactions.
            helper.AttachService(this);
        }

        // Return the resolved screen instance to the caller.
        return targetScreen;
    }

    public void OnMonoGameInitialize(GraphicsDevice graphicsDevice)
    {
        // Resolve the screen registered under DefaultScreenAttribute.
        Screen defaultScreen = this.ResolveScreen(typeof(DefaultScreenAttribute), "No default screen found.");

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

        // Check if the active screen is already of type TScreen before allocating a new instance.
        if (this.ScreenManager.ActiveScreen is TScreen currentScreen)
        {
            // Invoke the hook to notify subscribers that the screen change failed due to the target screen already being active.
            this.HookEngine.Execute<IScrenServiceChangeScreenFailHook>(hook =>
                hook.OnScrenServiceChangeScreenFail(this, currentScreen));
            return;
        }

        // Resolve a fresh instance of the target screen.
        Screen targetScreen = this.ResolveScreen(typeof(TScreen), $"No screen of type {typeof(TScreen).Name} found.");

        // Invoke the hook to notify subscribers that a screen change is being attempted.
        this.HookEngine.Execute<IScrenServiceChangeScreenHook>(hook =>
            hook.OnScrenServiceChangeScreen(this, targetScreen));

        // Disable the ScreenManager to prevent updates during the screen change process.
        this.ScreenManager.IsEnabled = false;

        // Replace the active screen with the target screen.
        this.ScreenManager.ReplaceScreen(targetScreen);

        // Invoke the hook to notify subscribers that the screen change was successful.
        this.HookEngine.Execute<IScrenServiceChangeScreenSuccessHook>(hook =>
            hook.OnScrenServiceChangeScreenSuccess(this, targetScreen));

        // Re-enable the ScreenManager after the screen change process is complete.
        this.ScreenManager.IsEnabled = true;
    }
}