using Autofac;
using Syntaxis.MonoGame.Screens;
using Syntaxis.MonoGame.Services;

namespace Syntaxis.MonoGame.Modules;

public class SyntaxisMonoGameModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        base.Load(builder);

        _ = builder.RegisterType<SyntaxisMonoGame>()
            .Keyed<SyntaxisMonoGame>("SyntaxisMonoGame")
            .As<SyntaxisMonoGame>()
            .SingleInstance();

        _ = builder.RegisterType<MainMenuScreen>()
            .As<Screen>()
            .SingleInstance();

        _ = builder.RegisterType<InGameScreen>()
            .As<Screen>()
            .SingleInstance();
    }
}