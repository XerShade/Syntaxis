using Microsoft.Xna.Framework;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameUpdateHook : IHookSubscriber
{
    void OnMonoGameUpdate(GameTime gameTime);
}