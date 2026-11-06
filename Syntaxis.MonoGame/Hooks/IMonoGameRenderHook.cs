using Microsoft.Xna.Framework;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameRenderHook : IHookSubscriber
{
    void OnMonoGameRender(GameTime gameTime);
}