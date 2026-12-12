using System;
using System.IO;

namespace ChilliSource.Core.Extensions;

/// <summary>
/// Helpers for embedded resources.
/// </summary>
public static class ResourceHelper
{
    /// <summary>
    /// Reads an embedded resource from the assembly that defines <paramref name="assemblyType"/>.
    /// </summary>
    /// <param name="assemblyType">Any type from the assembly that holds the resource.</param>
    /// <param name="resourceName">Full manifest resource name, e.g. "MyAssembly.Folder.File.txt".</param>
    /// <returns>The resource's bytes.</returns>
    /// <exception cref="FileNotFoundException">The assembly has no resource with that name.</exception>
    public static byte[] LoadEmbeddedResource(Type assemblyType, string resourceName)
    {
        if (assemblyType == null) throw new ArgumentNullException(nameof(assemblyType));
        var assembly = assemblyType.Assembly;

        using var resourceStream = assembly.GetManifestResourceStream(resourceName);
        if (resourceStream == null) throw new FileNotFoundException($"Resource '{resourceName}' not found in assembly '{assembly.FullName}'.");

        return resourceStream.ReadToByteArray();
    }
}
