using Syntaxis.Core.Hooks.Interfaces;
using Syntaxis.MonoGame.Services;

namespace Syntaxis.MonoGame.Hooks;

public interface IScrenServiceConstructedHook : IHookSubscriber
{
    void OnScrenServiceConstructed(ScreenService screenService);
}

public interface IScrenServiceInitializeHook : IHookSubscriber
{
    void OnScrenServiceInitialize(ScreenService screenService, Screen defaultScreen);
}

public interface IScrenServiceChangeScreenHook : IHookSubscriber
{
    void OnScrenServiceChangeScreen(ScreenService screenService, Screen targetScreen);
}

public interface IScrenServiceChangeScreenSuccessHook : IHookSubscriber
{
    void OnScrenServiceChangeScreenSuccess(ScreenService screenService, Screen targetScreen);
}

public interface IScrenServiceChangeScreenFailHook : IHookSubscriber
{
    void OnScrenServiceChangeScreenFail(ScreenService screenService, Screen targetScreen);
}