using Syntaxis.Core.Enumerations;
using Syntaxis.Core.Hooks.Extensions;
using Syntaxis.Core.Hooks.Interfaces;

namespace Syntaxis.Core.Hooks.Filters;

/// <summary>
/// Defines a filter for hook subscribers based on the current platform.
/// </summary>
/// <param name="currentPlatform"></param>
public class PlatformHookFilter(Platform currentPlatform) : IHookFilter
{
    /// <inheritdoc />
    public bool IsValid(IHookSubscriber subscriber) =>
        // Call the extension method to get the supported platform(s), and compare it with the specified platform.
        subscriber.GetHookPlatform().Matches(currentPlatform);
}