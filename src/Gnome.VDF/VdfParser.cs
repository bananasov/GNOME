using System.Text;

namespace Gnome.VDF;

/// <summary>
/// Parses Valve KeyValues (VDF) text into a <see cref="VdfNode" /> tree.
/// </summary>
public static class VdfParser
{
    /// <summary>
    /// Parses a Valve KeyValues document.
    /// </summary>
    /// <param name="text">The VDF text to parse.</param>
    /// <returns>The root node of the document.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">The document is malformed.</exception>
    public static VdfNode Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return new Parser(text).ParseRoot();
    }

    private sealed class Parser(string text)
    {
        private int index;

        public VdfNode ParseRoot()
        {
            var root = new VdfNode();
            ParseEntries(root, expectClosingBrace: false);
            return root;
        }

        private void ParseEntries(VdfNode node, bool expectClosingBrace)
        {
            while (true)
            {
                SkipWhitespaceAndComments();

                if (index >= text.Length)
                {
                    if (expectClosingBrace)
                        throw new FormatException("Unexpected end of VDF input.");

                    return;
                }

                if (text[index] == '}')
                {
                    index++;

                    if (expectClosingBrace)
                        return;

                    throw new FormatException("Unexpected closing brace.");
                }

                var key = ReadToken() ?? throw new FormatException("Expected a key.");

                SkipWhitespaceAndComments();

                if (index >= text.Length)
                    throw new FormatException("Expected a value.");

                if (text[index] == '{')
                {
                    index++;
                    var child = new VdfNode();
                    ParseEntries(child, expectClosingBrace: true);
                    node.Add(key, child);
                }
                else
                {
                    var value = ReadToken() ?? throw new FormatException("Expected a value.");
                    node.Add(key, value);
                }
            }
        }

        private string? ReadToken()
        {
            SkipWhitespaceAndComments();

            if (index >= text.Length)
                return null;

            if (text[index] == '"')
            {
                index++;
                var builder = new StringBuilder();

                while (index < text.Length)
                {
                    var c = text[index++];

                    if (c == '"')
                        return builder.ToString();

                    if (c == '\\' && index < text.Length)
                    {
                        var escaped = text[index++];
                        builder.Append(escaped switch
                        {
                            'n' => '\n',
                            't' => '\t',
                            'r' => '\r',
                            _ => escaped,
                        });
                    }
                    else
                    {
                        builder.Append(c);
                    }
                }

                throw new FormatException("Unterminated quoted string.");
            }

            var start = index;

            while (index < text.Length &&
                   !char.IsWhiteSpace(text[index]) &&
                   text[index] != '{' &&
                   text[index] != '}' &&
                   text[index] != '"')
            {
                index++;
            }

            return index > start ? text[start..index] : null;
        }

        private void SkipWhitespaceAndComments()
        {
            while (index < text.Length)
            {
                var c = text[index];

                if (char.IsWhiteSpace(c))
                {
                    index++;
                    continue;
                }

                if (c == '/' && index + 1 < text.Length && text[index + 1] == '/')
                {
                    index += 2;

                    while (index < text.Length && text[index] != '\n')
                        index++;

                    continue;
                }

                break;
            }
        }
    }
}
