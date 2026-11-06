using Syntaxis.MonoGame.Hooks;

namespace Syntaxis.MonoGame.Services.Interfaces;

public interface IScreenService : IMonoGameConstructedHook, IMonoGameInitializeHook, IMonoGameUpdateHook
{
    void ChangeScreen<TScreen>() where TScreen : Screen;
}