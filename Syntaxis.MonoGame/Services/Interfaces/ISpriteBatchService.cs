using Microsoft.Xna.Framework.Graphics;
using Syntaxis.MonoGame.Hooks;

namespace Syntaxis.MonoGame.Services.Interfaces;

public interface ISpriteBatchService : IMonoGameInitializeHook, IMonoGameLoadContentHook, IMonoGamePreRenderHook, IMonoGamePostRenderHook
{
    SpriteBatch Batch { get; }
}