using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using Syntaxis.Core.Hooks.Attributes;
using Syntaxis.MonoGame.Hooks;
using Syntaxis.MonoGame.Services.Interfaces;

namespace Syntaxis.MonoGame.Services;

/// <summary>
/// Provides camera initialization and view matrix management for a MonoGame application.
/// </summary>
/// <remarks>The camera is initialized from the graphics device supplied during MonoGame initialization or content
/// loading.</remarks>
[HookDependencies(typeof(GraphicsDeviceService))]
public class CameraService() : ICameraService, IMonoGameInitializeHook, IMonoGameLoadContentHook
{
    /// <summary>
    /// Gets or sets the graphics device used to render the application.
    /// </summary>
    protected virtual GraphicsDevice GraphicsDevice { get; set; } = default!;
    /// <summary>
    /// Gets or sets the orthographic camera.
    /// </summary>
    protected virtual OrthographicCamera Camera { get; set; } = default!;

    /// <inheritdoc />
    public virtual bool IsCameraInitialized 
        => this.Camera is not null;

    /// <inheritdoc />
    public virtual Matrix GetViewMatrix()
        => !this.IsCameraInitialized && !this.InitializeCamera()
            ? Matrix.Identity : this.Camera.GetViewMatrix();

    /// <inheritdoc />
    public void OnMonoGameInitialize(GraphicsDevice graphicsDevice)
    {
        // Store the graphics device reference for camera initialization.
        this.GraphicsDevice ??= graphicsDevice;

        // Initialize the camera if it hasn't been initialized yet.
        if (!this.IsCameraInitialized)
        {
            // Initialize the camera and handle any potential initialization failures.
            _ = this.InitializeCamera();
        }
    }

    /// <inheritdoc />
    public void OnMonoGameLoadContent(GraphicsDevice graphicsDevice, ContentManager contentManager)
    {
        // Store the graphics device reference for camera initialization.
        this.GraphicsDevice ??= graphicsDevice;

        // Initialize the camera if it hasn't been initialized yet.
        if (!this.IsCameraInitialized)
        {
            // Initialize the camera and handle any potential initialization failures.
            _ = this.InitializeCamera();
        }
    }

    /// <summary>
    /// Initializes the orthographic camera.
    /// </summary>
    /// <remarks>The graphics device must be available before initialization. If called after initialization, the existing camera will be disposed and a new one will be created.</remarks>
    /// <returns>true if the camera was initialized successfully; otherwise, false.</returns>
    protected virtual bool InitializeCamera()
    {
        // Check if the graphics device is available before creating the camera.
        if (this.GraphicsDevice is null)
        { return false; }

        // Create an orthographic camera using the current graphics device.
        this.Camera = new OrthographicCamera(this.GraphicsDevice);

        // Return true to indicate successful initialization.
        return true;
    }
}