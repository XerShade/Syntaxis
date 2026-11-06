using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Syntaxis.MonoGame.Hooks;

namespace Syntaxis.MonoGame.Services.Interfaces;

public interface IGraphicsDeviceService : 
    IMonoGameConstructedHook, IMonoGameInitializeHook, IMonoGameLoadContentHook,
    IMonoGamePreRenderHook
{
    GraphicsDevice GraphicsDevice { get; }
    GraphicsDeviceManager GraphicsDeviceManager { get; }
    bool IsInitialized { get; }

    void SetClearColor(Color color);
}