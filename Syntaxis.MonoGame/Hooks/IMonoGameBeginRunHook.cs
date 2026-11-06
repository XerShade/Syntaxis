using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameBeginRunHook : IHookSubscriber
{
    void OnMonoGameBeginRun();
}