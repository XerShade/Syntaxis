using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Syntaxis.Core.Hooks.Interfaces;
using Syntaxis.MonoGame.Contexts;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameActivatedHook : IHookSubscriber
{
    void OnMonoGameActivated(object sender, EventArgs args);
}

public interface IMonoGameBeginRunHook : IHookSubscriber
{
    void OnMonoGameBeginRun();
}

public interface IMonoGameConstructedHook : IHookSubscriber
{
    void OnMonoGameConstructed(XnaGame game, GraphicsDeviceManager graphicsDeviceManager);
}

public interface IMonoGameDeactivatedHook : IHookSubscriber
{
    void OnMonoGameDeactivated(object sender, EventArgs args);
}

public interface IMonoGameDisposeHook : IHookSubscriber
{
    void OnMonoGameDispose(bool disposing);
}

public interface IMonoGameEndRunHook : IHookSubscriber
{
    void OnMonoGameEndRun();
}

public interface IMonoGameExitingHook : IHookSubscriber
{
    void OnMonoGameExiting(object sender, ExitingEventArgs args);
}

public interface IMonoGameInitializeHook : IHookSubscriber
{
    void OnMonoGameInitialize(GraphicsDevice graphicsDevice);
}

public interface IMonoGameLoadContentHook : IHookSubscriber
{
    void OnMonoGameLoadContent(GraphicsDevice graphicsDevice, ContentManager contentManager);
}

public interface IMonoGamePostRenderHook : IHookSubscriber
{
    void OnMonoGamePostRender();
}

public interface IMonoGamePreRenderHook : IHookSubscriber
{
    void OnMonoGamePreRender(RenderContext context);
}

public interface IMonoGameRenderHook : IHookSubscriber
{
    void OnMonoGameRender(GameTime gameTime);
}

public interface IMonoGameUnloadContentHook : IHookSubscriber
{
    void OnMonoGameUnloadContent(ContentManager contentManager);
}

public interface IMonoGameUpdateHook : IHookSubscriber
{
    void OnMonoGameUpdate(GameTime gameTime);
}
