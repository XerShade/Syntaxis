using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Syntaxis.MonoGame.Contexts;

namespace Syntaxis.MonoGame.Services;

public class GraphicsDeviceService : IGraphicsDeviceService
{
    public virtual GraphicsDeviceManager GraphicsDeviceManager { get; protected set; } = default!;
    public virtual GraphicsDevice GraphicsDevice { get; protected set; } = default!;

    public virtual Color ClearColor { get; protected set; } = Color.CornflowerBlue;

    public virtual bool IsInitialized
        => this.GraphicsDeviceManager is not null
        && this.GraphicsDevice is not null;

    public virtual void SetClearColor(Color color)
    {
        if (color != this.ClearColor)
        {
            this.ClearColor = color;
        }
    }

    public void OnMonoGameConstructed(XnaGame game, GraphicsDeviceManager graphicsDeviceManager) 
        => this.GraphicsDeviceManager ??= graphicsDeviceManager;

    public void OnMonoGameInitialize(GraphicsDevice graphicsDevice)
        => this.GraphicsDevice ??= graphicsDevice;

    public void OnMonoGameLoadContent(GraphicsDevice graphicsDevice, ContentManager contentManager)
        => this.GraphicsDevice ??= graphicsDevice;

    public void OnMonoGamePreRender(RenderContext context)
        => this.GraphicsDevice.Clear(this.ClearColor);
}