using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Syntaxis.Core.Hooks.Attributes;
using Syntaxis.MonoGame.Contexts;
using Syntaxis.MonoGame.Services.Interfaces;

namespace Syntaxis.MonoGame.Services;

[HookDependencies(typeof(GraphicsDeviceService), typeof(CameraService))]
public class SpriteBatchService(IGraphicsDeviceService graphicsDeviceService, ICameraService cameraService) : ISpriteBatchService
{
    protected virtual IGraphicsDeviceService GraphicsDeviceService { get; } = graphicsDeviceService;
    protected virtual ICameraService CameraService { get; } = cameraService;
    public virtual SpriteBatch Batch { get; protected set; } = default!;

    public void OnMonoGameInitialize(GraphicsDevice graphicsDevice)
        => this.Batch ??= new SpriteBatch(graphicsDevice);

    public void OnMonoGameLoadContent(GraphicsDevice graphicsDevice, ContentManager contentManager)
        => this.Batch ??= new SpriteBatch(graphicsDevice);

    public void OnMonoGamePreRender(RenderContext context) 
        => this.Batch.Begin(
            transformMatrix: this.CameraService.Camera.GetViewMatrix(),
            samplerState: SamplerState.PointWrap,
            sortMode: SpriteSortMode.Deferred
            );

    public void OnMonoGamePostRender()
        => this.Batch.End();
}