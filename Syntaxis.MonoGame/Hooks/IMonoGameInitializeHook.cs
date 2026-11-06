using Microsoft.Xna.Framework.Graphics;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameInitializeHook : IHookSubscriber
{
    void OnMonoGameInitialize(GraphicsDevice graphicsDevice);
}