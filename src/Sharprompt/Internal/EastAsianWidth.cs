using System.Text;

using Break = Sharprompt.Internal.UnicodeData.Break;

namespace Sharprompt.Internal;

/// <summary>
/// Estimates terminal column widths for Unicode text elements, including combining characters and emoji sequences.
/// </summary>
internal static class EastAsianWidth
{
    /// <summary>
    /// Measures Unicode text elements in terminal columns, treating supported emoji sequences as a single wide element.
    /// </summary>
    /// <param name="value">The Unicode text to measure.</param>
    /// <returns>The estimated number of occupied terminal columns.</returns>
    public static int GetWidth(this string value)
    {
        var boundary = new GraphemeBoundary();
        var width = 0;
        var clusterWidth = 0;
        var hasHangulBase = false;
        var hasPictograph = false;
        var emojiSequence = false;

        foreach (var rune in value.EnumerateRunes())
        {
            var properties = UnicodeData.Lookup(rune.Value);

            if (boundary.Advance(properties))
            {
                width += clusterWidth;
                clusterWidth = 0;
                hasHangulBase = false;
                hasPictograph = false;
                emojiSequence = false;
            }

            // GB9b attaches Prepend characters to the cluster, but their columns
            // are independent of the emoji presentation that follows.
            if (properties.Boundary == Break.Prepend)
            {
                width += properties.Width;
                continue;
            }

            // GB6–GB8 join Hangul components into one syllable. Its leading
            // consonant or precomposed syllable already occupies two columns.
            // Break.V also includes non-Hangul characters outside the BMP.
            if (rune.IsBmp && properties.Boundary is Break.L or Break.V or Break.T or Break.LV or Break.LVT)
            {
                if (hasHangulBase)
                {
                    continue;
                }

                hasHangulBase = properties.Boundary is Break.L or Break.LV or Break.LVT;
            }

            // A joined pictograph, emoji presentation selector, modifier or keycap
            // makes the emoji two columns. Flag pairs already sum to two.
            emojiSequence |= rune.Value is 0xFE0F or 0x20E3 or (>= 0x1F3FB and <= 0x1F3FF)
                || (properties.Pictographic && hasPictograph);
            hasPictograph |= properties.Pictographic;

            clusterWidth += properties.Width;

            if (emojiSequence && clusterWidth > 0)
            {
                clusterWidth = 2;
            }
        }

        return width + clusterWidth;
    }
}
