using Autofac;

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
    }
}