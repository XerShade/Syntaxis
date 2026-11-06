using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameDeactivatedHook : IHookSubscriber
{
    void OnMonoGameDeactivated(object sender, EventArgs args);
}