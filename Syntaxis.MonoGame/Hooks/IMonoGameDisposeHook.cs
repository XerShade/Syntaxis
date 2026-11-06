using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameDisposeHook : IHookSubscriber
{
    void OnMonoGameDispose(bool disposing);
}