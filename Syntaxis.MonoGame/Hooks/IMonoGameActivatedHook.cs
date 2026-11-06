using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameActivatedHook : IHookSubscriber
{
    void OnMonoGameActivated(object sender, EventArgs args);
}