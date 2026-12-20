using System.Text.Json.Serialization;
using Gnome.Models.Profiles;
using Gnome.Models.Settings;

namespace Gnome.Services.Storage;

/// <summary>
/// Provides source-generated JSON serialization for GNOME data files.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    WriteIndented = true)]
[JsonSerializable(typeof(GameProfile))]
[JsonSerializable(typeof(AppSettings))]
public sealed partial class GnomeJsonContext : JsonSerializerContext
{
}
