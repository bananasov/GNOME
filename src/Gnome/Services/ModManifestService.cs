using System.Text.Json;
using Gnome.Models.Manifest;
using Gnome.Models.Manifest.Dto;

namespace Gnome.Services;

/// <summary>
/// Loads mod manifests from the NOMNOM manifest source.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="ModManifestService"/> class.
/// </remarks>
/// <param name="httpClient">The HTTP client to use, or <see langword="null" /> to create one.</param>
/// <param name="manifestUri">The manifest URL, or <see langword="null" /> to use <see cref="DefaultManifestUri"/>.</param>
public sealed class ModManifestService(HttpClient? httpClient = null, Uri? manifestUri = null) : IModManifestService, IDisposable
{
    /// <summary>
    /// The default NOMNOM manifest URL.
    /// </summary>
    public static readonly Uri DefaultManifestUri = new(
        "https://raw.githubusercontent.com/KopterBuzz/NOMNOM/refs/heads/main/manifest/manifest.json");

    private readonly HttpClient httpClient = httpClient ?? new HttpClient();
    private readonly Uri manifestUri = manifestUri ?? DefaultManifestUri;
    private readonly bool ownsClient = httpClient is null;

    /// <inheritdoc />
    public async Task<IReadOnlyList<ModManifest>> GetManifestsAsync(CancellationToken cancellationToken = default)
    {
        await using var stream = await httpClient.GetStreamAsync(manifestUri, cancellationToken);
        var dtos = await JsonSerializer.DeserializeAsync<List<ModManifestDto>>(
            stream,
            cancellationToken: cancellationToken) ?? [];

        return [.. dtos.Select(dto => dto.ToModel())];
    }

    /// <summary>
    /// Releases the HTTP client when this service owns it.
    /// </summary>
    public void Dispose()
    {
        if (ownsClient)
            httpClient.Dispose();
    }
}
