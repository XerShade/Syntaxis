using Microsoft.Extensions.FileProviders;

namespace Syntaxis.Core.Services.Helpers;

/// <summary>
/// An implementation of <see cref="IDirectoryContents"/> that wraps an enumerable of <see cref="IFileInfo"/> instances.
/// </summary>
/// <param name="entries">The enumerable of <see cref="IFileInfo"/> instances.</param>
public class EnumerableDirectoryContents(IEnumerable<IFileInfo> entries) : IDirectoryContents
{
    /// <summary>
    /// The enumerable of <see cref="IFileInfo"/> instances.
    /// </summary>
    private readonly IEnumerable<IFileInfo> Entries = entries ?? [];

    /// <summary>
    /// Checks to see if the collection contains any <see cref="IFileInfo"/> instances.
    /// </summary>
    public bool Exists
        => this.Entries.Any();

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    /// <returns>An enumerator that can be used to iterate through the collection.</returns>
    public IEnumerator<IFileInfo> GetEnumerator()
        => this.Entries.GetEnumerator();

    /// <summary>
    /// Returns an enumerator that iterates through a collection.
    /// </summary>
    /// <returns>An enumerator that can be used to iterate through the collection.</returns>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        => this.Entries.GetEnumerator();
}