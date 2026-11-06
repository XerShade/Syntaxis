using Microsoft.Xna.Framework.Content;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameUnloadContentHook : IHookSubscriber
{
    void OnMonoGameUnloadContent(ContentManager contentManager);
}