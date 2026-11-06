using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Syntaxis.MonoGame.Screens.Attributes;
using Syntaxis.MonoGame.Screens.Interfaces;
using Syntaxis.MonoGame.Services.Interfaces;

namespace Syntaxis.MonoGame.Screens;

[DefaultScreen]
public class MainMenuScreen(IGraphicsDeviceService graphicsDeviceService,
    ISpriteBatchService spriteBatchService) : Screen, IScreenServiceHelper
{
    protected IScreenService ScreenService { get; set; } = default!;
    protected IGraphicsDeviceService GraphicsService { get; init; } = graphicsDeviceService;
    protected ISpriteBatchService SpriteBatch { get; init; } = spriteBatchService;

    public override void OnActivated()
    {
        base.OnActivated();

        this.GraphicsService.SetClearColor(Color.CornflowerBlue);
    }

    public override void Update(GameTime gameTime)
    {
        KeyboardState keyboard = Keyboard.GetState();

        if (keyboard.IsKeyDown(Keys.Enter))
        {
            this.ScreenService.ChangeScreen<InGameScreen>();
        }
    }

    public override void Draw(GameTime gameTime)
    {
        // Do nothing right now.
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