using Microsoft.Xna.Framework.Content;
using Syntaxis.MonoGame.Hooks;

namespace Syntaxis.MonoGame.Services.Interfaces;

public interface IContentManagerService : IMonoGameConstructedHook, IMonoGameLoadContentHook
{
    ContentManager Content { get; }
    bool IsInitialized { get; }
}