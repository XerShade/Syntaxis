using Microsoft.Xna.Framework;
using Syntaxis.Core.Enumerations;
using Syntaxis.Core.Hooks.Interfaces;
using Syntaxis.MonoGame.Contexts;
using Syntaxis.MonoGame.Hooks;

namespace Syntaxis.MonoGame;

public class SyntaxisMonoGame : XnaGame
{
    protected virtual IHookEngine HookEngine { get; init; }
    protected virtual GraphicsDeviceManager GraphicsDeviceManager { get; init; }

    public SyntaxisMonoGame(IHookEngine hookEngine, Platform platform)
    {
        this.HookEngine = hookEngine.InitializeHooks(platform);
        this.GraphicsDeviceManager = new(this);

        this.IsMouseVisible = true;

        this.HookEngine.Execute<IMonoGameConstructedHook>(hook =>
            hook.OnMonoGameConstructed(this, this.GraphicsDeviceManager));
    }

    protected override void Initialize()
    {
        base.Initialize();

        this.HookEngine.Execute<IMonoGameInitializeHook>(hook =>
            hook.OnMonoGameInitialize(this.GraphicsDevice));
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        this.HookEngine.Execute<IMonoGameLoadContentHook>(hook =>
            hook.OnMonoGameLoadContent(this.GraphicsDevice, this.Content));
    }

    protected override void BeginRun()
    {
        base.BeginRun();

        this.HookEngine.Execute<IMonoGameBeginRunHook>(hook =>
            hook.OnMonoGameBeginRun());
    }

    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        this.HookEngine.Execute<IMonoGameUpdateHook>(hook =>
            hook.OnMonoGameUpdate(gameTime));
    }

    protected override bool BeginDraw()
    {
        RenderContext renderContext = new() { ShouldDraw = base.BeginDraw() };

        this.HookEngine.Execute<IMonoGamePreRenderHook>(hook =>
            hook.OnMonoGamePreRender(renderContext));

        return renderContext.ShouldDraw;
    }

    protected override void Draw(GameTime gameTime)
    {
        base.Draw(gameTime);

        this.HookEngine.Execute<IMonoGameRenderHook>(hook =>
            hook.OnMonoGameRender(gameTime));
    }

    protected override void EndDraw()
    {
        this.HookEngine.Execute<IMonoGamePostRenderHook>(hook =>
            hook.OnMonoGamePostRender());

        base.EndDraw();
    }

    protected override void EndRun()
    {
        base.EndRun();

        this.HookEngine.Execute<IMonoGameEndRunHook>(hook =>
            hook.OnMonoGameEndRun());
    }

    protected override void UnloadContent()
    {
        base.UnloadContent();

        this.HookEngine.Execute<IMonoGameUnloadContentHook>(hook =>
            hook.OnMonoGameUnloadContent(this.Content));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        this.HookEngine.Execute<IMonoGameDisposeHook>(hook =>
            hook.OnMonoGameDispose(disposing));
    }

    protected override void OnActivated(object sender, EventArgs args)
    {
        base.OnActivated(sender, args);

        this.HookEngine.Execute<IMonoGameActivatedHook>(hook =>
            hook.OnMonoGameActivated(sender, args));
    }

    protected override void OnDeactivated(object sender, EventArgs args)
    {
        base.OnDeactivated(sender, args);

        this.HookEngine.Execute<IMonoGameDeactivatedHook>(hook =>
            hook.OnMonoGameDeactivated(sender, args));
    }

    protected override void OnExiting(object sender, ExitingEventArgs args)
    {
        base.OnExiting(sender, args);

        this.HookEngine.Execute<IMonoGameExitingHook>(hook =>
            hook.OnMonoGameExiting(sender, args));
    }
}