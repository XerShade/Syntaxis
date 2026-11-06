using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameEndRunHook : IHookSubscriber
{
    void OnMonoGameEndRun();
}