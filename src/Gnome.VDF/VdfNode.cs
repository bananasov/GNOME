namespace Gnome.VDF;

/// <summary>
/// Represents a node in a Valve KeyValues document.
/// </summary>
public sealed class VdfNode
{
    private readonly Dictionary<string, object> values = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the child values of this node.
    /// </summary>
    /// <value>The child values keyed by name.</value>
    public IReadOnlyDictionary<string, object> Values => values;

    /// <summary>
    /// Gets a string value by key.
    /// </summary>
    /// <param name="key">The key to look up.</param>
    /// <returns>The string value, or <see langword="null" /> if the key is missing or is not a string.</returns>
    public string? GetString(string key) =>
        values.TryGetValue(key, out var value) ? value as string : null;

    /// <summary>
    /// Gets a child node by key.
    /// </summary>
    /// <param name="key">The key to look up.</param>
    /// <returns>The child node, or <see langword="null" /> if the key is missing or is not a node.</returns>
    public VdfNode? GetNode(string key) =>
        values.TryGetValue(key, out var value) ? value as VdfNode : null;

    /// <summary>
    /// Tries to get a value by key.
    /// </summary>
    /// <param name="key">The key to look up.</param>
    /// <param name="value">The value if found.</param>
    /// <returns><see langword="true" /> if the key exists; otherwise, <see langword="false" />.</returns>
    public bool TryGetValue(string key, out object value) => values.TryGetValue(key, out value!);

    internal void Add(string key, object value) => values[key] = value;
}
