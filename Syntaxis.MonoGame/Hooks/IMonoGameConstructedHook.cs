using Microsoft.Xna.Framework;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGameConstructedHook : IHookSubscriber
{
    void OnMonoGameConstructed(XnaGame game, GraphicsDeviceManager graphicsDeviceManager);
}