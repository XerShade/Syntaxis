using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGamePostRenderHook : IHookSubscriber
{
    void OnMonoGamePostRender();
}