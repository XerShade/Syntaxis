using Microsoft.Xna.Framework;
using MonoGame.Extended;
using Syntaxis.MonoGame.Hooks;

namespace Syntaxis.MonoGame.Services.Interfaces;

public interface ICameraService : IMonoGameInitializeHook, IMonoGameLoadContentHook, IMonoGameUpdateHook
{
    OrthographicCamera Camera { get; }
    bool IsInitialized { get; }

    /**
     * Temporary Camera Functions
     */
    void MoveCamera(Vector2 position);
    void RotateCamera(float rotation);
    void ScaleCamera(float scale);
    void Reset();
}