using Autofac;
using Autofac.Builder;
using Microsoft.Extensions.DependencyInjection;
using Syntaxis.Core.Hooks.Extensions;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.Core.Hooks;

/// <summary>
/// A class that registers all hooks in the specified module assembly into the Autofac container builder.
/// </summary>
public class HookDiscoveryAutofacModule : Autofac.Module
{
    /// <inheritdoc />
    protected override void Load(ContainerBuilder builder)
    {
        // Validate arguments.
        ArgumentNullException.ThrowIfNull(builder);

        // Call the base implementation
        base.Load(builder);

        // Before we do anything else, let's get the easy registration out of the way.
        _ = builder.RegisterType<HookEngine>()
            .Keyed<IHookEngine>("HookEngine")
            .As<IHookEngine>()
            .AsSelf()
            .SingleInstance();

        // Discover hook filters and register them to the container.
        this.DiscoverHookFilters(builder);

        // Discover hooks and register them to the container.
        this.DiscoverHooks(builder);
    }

    /// <summary>
    /// Discovers all hook filters in the specified module assembly and registers them to the Autofac container builder.
    /// </summary>
    /// <param name="builder">The container builder to register the discovered hook filters to.</param>
    protected virtual void DiscoverHookFilters(ContainerBuilder builder)
    {
        // Get valid hook concrete types using reflection.
        List<Type> hookFilterTypes = [.. AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(t => typeof(IHookFilter).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)];

        // Iterate over the sorted hook types and register them to Autofac.
        foreach (Type type in hookFilterTypes)
        {
            // Register the concrete type and tie it to every hook interface it implements.
            IRegistrationBuilder<object, ConcreteReflectionActivatorData, SingleRegistrationStyle> registration = builder.RegisterType(type)
                .Keyed(HookAttributeExtensions.GetHookName(type), type)
                .InstancePerLifetimeScope()
                .AsImplementedInterfaces()
                .AsSelf();
        }
    }

    /// <summary>
    /// Discovers all hooks in the specified module assembly and registers them to the Autofac container builder.
    /// </summary>
    /// <param name="builder">The container builder to register the discovered hooks to.</param>
    protected virtual void DiscoverHooks(ContainerBuilder builder)
    {
        // Get valid hook concrete types using reflection.
        List<Type> hookTypes = [.. AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(t => typeof(IHookSubscriber).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)];

        // Sort the hook types according to their internal dependencies.
        IReadOnlyList<Type> sortedHookTypes = HookDependencySorterExtensions.Sort(hookTypes);

        // Iterate over the sorted hook types and register them to Autofac.
        foreach (Type type in sortedHookTypes)
        {
            // Register the concrete type and tie it to every hook interface it implements.
            IRegistrationBuilder<object, ConcreteReflectionActivatorData, SingleRegistrationStyle> registration = builder.RegisterType(type)
                .Keyed(HookAttributeExtensions.GetHookName(type), type)
                .AsImplementedInterfaces()
                .AsSelf();

            // Assign the lifecycle scope dynamically based on the metadata attribute.
            switch (HookAttributeExtensions.GetHookLifetime(type))
            {
                case ServiceLifetime.Singleton:
                    _ = registration.SingleInstance();
                    break;

                case ServiceLifetime.Scoped:
                    _ = registration.InstancePerLifetimeScope();
                    break;

                case ServiceLifetime.Transient:
                    _ = registration.InstancePerDependency();
                    break;
            }
        }
    }
}
