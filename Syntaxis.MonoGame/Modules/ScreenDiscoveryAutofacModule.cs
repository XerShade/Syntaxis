using Autofac;
using Autofac.Builder;
using Syntaxis.MonoGame.Screens.Attributes;
using System.Reflection;
using Module = Autofac.Module;

namespace Syntaxis.MonoGame.Modules;

public class ScreenDiscoveryAutofacModule(params Assembly[] assemblies) : Module
{
    public ScreenDiscoveryAutofacModule() : this([])
    {
    }

    protected override void Load(ContainerBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.Load(builder);

        Assembly hostAssembly = typeof(ScreenDiscoveryAutofacModule).Assembly;
        string hostAssemblyName = hostAssembly.GetName().Name!;
        string extendedScreensAssemblyName = typeof(Screen).Assembly.GetName().Name!;

        Type[] screenTypes = [.. GetCandidateAssemblies(assemblies, hostAssembly, hostAssemblyName, extendedScreensAssemblyName)
            .SelectMany(GetLoadableTypes)
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(Screen).IsAssignableFrom(t))];

        foreach (Type screenType in screenTypes)
        {
            IRegistrationBuilder<object, ConcreteReflectionActivatorData, SingleRegistrationStyle> registration = builder.RegisterType(screenType)
                .Keyed<Screen>(screenType)
                .InstancePerDependency();

            if (Attribute.IsDefined(screenType, typeof(DefaultScreenAttribute), inherit: true))
            {
                _ = registration.Keyed<Screen>(typeof(DefaultScreenAttribute));
            }
        }
    }

    private static IEnumerable<Assembly> GetCandidateAssemblies(
        Assembly[] explicitAssemblies,
        Assembly hostAssembly,
        string hostAssemblyName,
        string extendedScreensAssemblyName)
    {
        HashSet<Assembly> loaded = explicitAssemblies is { Length: > 0 }
            ? [.. explicitAssemblies]
            : [.. AppDomain.CurrentDomain.GetAssemblies(), hostAssembly, Assembly.GetExecutingAssembly()];

        return loaded.Where(a =>
        {
            if (a.IsDynamic || a == typeof(Screen).Assembly)
            {
                return false;
            }

            if (a == hostAssembly)
            {
                return true;
            }

            try
            {
                return a.GetReferencedAssemblies().Any(r =>
                    r.Name == hostAssemblyName ||
                    r.Name == extendedScreensAssemblyName);
            }
            catch
            {
                return false;
            }
        });
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(t => t is not null)!;
        }
    }
}
