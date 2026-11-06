using Microsoft.Xna.Framework;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameExitingHook : IHookSubscriber
{
    void OnMonoGameExiting(object sender, ExitingEventArgs args);
}