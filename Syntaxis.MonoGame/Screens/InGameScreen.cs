using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Syntaxis.MonoGame.Screens.Interfaces;
using Syntaxis.MonoGame.Services.Interfaces;

namespace Syntaxis.MonoGame.Screens;

public class InGameScreen(IGraphicsDeviceService graphicsDeviceService,
    IContentManagerService contentManagerService,
    ISpriteBatchService spriteBatchService,
    ICameraService cameraService) : Screen, IScreenServiceHelper
{
    protected IScreenService ScreenService { get; set; } = default!;
    protected IGraphicsDeviceService GraphicsService { get; init; } = graphicsDeviceService;
    protected IContentManagerService ContentManager { get; init; } = contentManagerService;
    protected ISpriteBatchService SpriteBatch { get; init; } = spriteBatchService;
    protected ICameraService Camera { get; init; } = cameraService;

    public override void OnActivated()
    {
        base.OnActivated();

        this.GraphicsService.SetClearColor(Color.Orange);
    }

    public override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Enter))
        {
            this.ScreenService.ChangeScreen<MainMenuScreen>();
        }
    }

    public override void Draw(GameTime gameTime)
    {
        Texture2D texture = this.ContentManager.Content.Load<Texture2D>("Graphics/Characters/TimeFantasy/chara5");

        this.SpriteBatch.Batch.Draw(texture, Vector2.Zero, Color.White);
    }

    public void AttachService(IScreenService service)
        => this.ScreenService = service;

    public override void Dispose()
    {
        base.Dispose();

        GC.SuppressFinalize(this);

        this.ScreenService = default!;
    }
}