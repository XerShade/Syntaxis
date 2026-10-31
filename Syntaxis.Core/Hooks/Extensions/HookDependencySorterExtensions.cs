using Syntaxis.Core.Hooks.Attributes;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.Core.Hooks.Extensions;

/// <summary>
/// Provides extension methods for sorting hook types based on their dependencies.
/// </summary>
public static class HookDependencySorterExtensions
{
    /// <summary>
    /// Sorts discovered hook types according to their <see cref="HookDependenciesAttribute"/> declarations.
    /// </summary>
    /// <param name="hookTypes">The hook subscriber types to order.</param>
    /// <returns>The types in dependency order.</returns>
    /// <exception cref="InvalidOperationException">
    /// A type is not a hook subscriber, a dependency is missing, or the dependencies contain a cycle.
    /// </exception>
    public static IReadOnlyList<Type> Sort(IReadOnlyCollection<Type> hookTypes)
    {
        // Create a map of hook types to their dependencies.
        Dictionary<Type, IReadOnlyCollection<Type>> hookDependenciesMap = [];

        // Iterate over the hook types and validate their dependencies.
        foreach (Type type in hookTypes)
        {
            // Ensure the type implements IHookSubscriber.
            if (!typeof(IHookSubscriber).IsAssignableFrom(type))
            {
                throw new InvalidOperationException($"Type '{type.FullName}' does not implement IHookSubscriber.");
            }

            // Fetch the dependencies from the metadata attribute, if any.
            hookDependenciesMap[type] = HookAttributeExtensions.GetHookDependencies(type);
        }

        // Create a list to hold the sorted, visiting, and visited types.
        List<Type> sorted = [];
        HashSet<Type> visiting = [];
        HashSet<Type> visited = [];

        // Visit dependencies first so the returned list is ready for sequential registration.
        foreach (Type hookType in hookTypes)
        {
            // Visit the hook type.
            Visit(hookType, hookDependenciesMap, visiting, visited, sorted);
        }

        // Return the sorted list.
        return sorted;
    }

    /// <summary>
    /// Visits the specified hook type and its dependencies.
    /// </summary>
    /// <param name="hookType">The hook type being visited.</param>
    /// <param name="dependencyMap">The map of hook types to their dependencies.</param>
    /// <param name="visiting">The set of types currently being visited.</param>
    /// <param name="visited">The set of types that have been visited.</param>
    /// <param name="sorted">The list of types in dependency order.</param>
    /// <exception cref="InvalidOperationException"></exception>
    private static void Visit(Type hookType, IReadOnlyDictionary<Type, IReadOnlyCollection<Type>> dependencyMap, HashSet<Type> visiting, HashSet<Type> visited, List<Type> sorted)
    {
        // If the hook type is already visited, return.
        if (visited.Contains(hookType))
        {
            return;
        }

        // If the hook type is already being visited, throw an exception.
        if (!visiting.Add(hookType))
        {
            throw new InvalidOperationException(
                $"Circular hook dependency detected involving '{hookType.Name}' ({hookType.FullName}).");
        }

        // Visit the hook type's dependencies.
        if (dependencyMap.TryGetValue(hookType, out IReadOnlyCollection<Type>? dependencies))
        {
            // Iterate over the dependencies and visit them.
            foreach (Type dependencyType in dependencies)
            {
                // If the dependency type is not in the map, throw an exception.
                if (!dependencyMap.ContainsKey(dependencyType))
                {
                    throw new InvalidOperationException(
                        $"Hook '{hookType.Name}' depends on '{dependencyType.FullName}', but that hook type was not discovered in the provided assembly.");
                }

                // Visit the dependency type.
                Visit(dependencyType, dependencyMap, visiting, visited, sorted);
            }
        }

        // Remove the hook type from the visiting set and add it to the visited set.
        _ = visiting.Remove(hookType);
        _ = visited.Add(hookType);

        // Add the hook type to the sorted list.
        sorted.Add(hookType);
    }
}