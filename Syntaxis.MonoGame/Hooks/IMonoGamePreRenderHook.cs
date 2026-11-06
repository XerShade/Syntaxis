using Syntaxis.Core.Hooks.Interfaces;
using Syntaxis.MonoGame.Contexts;

namespace Syntaxis.MonoGame.Hooks;

public interface IMonoGamePreRenderHook : IHookSubscriber
{
    void OnMonoGamePreRender(RenderContext context);
}