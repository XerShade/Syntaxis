using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameLoadContentHook : IHookSubscriber
{
    void OnMonoGameLoadContent(GraphicsDevice graphicsDevice, ContentManager contentManager);
}