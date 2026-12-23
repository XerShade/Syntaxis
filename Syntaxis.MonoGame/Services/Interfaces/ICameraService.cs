using Microsoft.Xna.Framework;

namespace Syntaxis.MonoGame.Services.Interfaces;

/// <summary>
/// Defines a contract for a camera service that provides access to the camera view matrix and initialization state.
/// </summary>
public interface ICameraService
{
    /// <summary>
    /// Gets a value indicating whether the camera is initialized.
    /// </summary>
    bool IsCameraInitialized { get; }

    /// <summary>
    /// Gets the camera view matrix.
    /// </summary>
    /// <returns>The camera view matrix, or the identity matrix when the camera cannot be initialized.</returns>
    Matrix GetViewMatrix();
}