using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Syntaxis.MonoGame.Services.Interfaces;

namespace Syntaxis.MonoGame.Services;

public class ContentManagerService : IContentManagerService
{
    public virtual ContentManager Content { get; protected set; } = default!;

    public virtual bool IsInitialized
        => this.Content is not null;

    public void OnMonoGameConstructed(XnaGame game, GraphicsDeviceManager graphicsDeviceManager) 
        => game.Content.RootDirectory = "Assets";

    public void OnMonoGameLoadContent(GraphicsDevice graphicsDevice, ContentManager contentManager)
        => this.Content ??= contentManager;
}