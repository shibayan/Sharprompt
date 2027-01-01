namespace Sharprompt.Internal;

/// <summary>
/// Unicode properties used for terminal layout and extended grapheme boundaries.
/// </summary>
internal static partial class UnicodeData
{
    internal enum Break : byte
    {
        Other, CR, LF, Control, Extend, ZWJ, RegionalIndicator, Prepend, SpacingMark, L, V, T, LV, LVT
    }

    internal enum Indic : byte
    {
        None, Consonant, Extend, Linker
    }

    internal readonly record struct Range(int Start, byte Width, Break Boundary, Indic Conjunct = Indic.None, bool Pictographic = false);

    internal static Range Lookup(int scalar)
    {
        if (scalar is >= 0x20 and <= 0x7E)
        {
            return new Range(0x20, 1, Break.Other);
        }

        var left = 0;
        var right = s_ranges.Length;

        while (left + 1 < right)
        {
            var middle = (left + right) / 2;

            if (s_ranges[middle].Start <= scalar)
            {
                left = middle;
            }
            else
            {
                right = middle;
            }
        }

        var range = s_ranges[left];

        // Every 28th precomposed Hangul syllable has no trailing consonant.
        if (range.Boundary == Break.LV && (scalar - 0xAC00) % 28 != 0)
        {
            return range with { Boundary = Break.LVT };
        }

        return range;
    }
}
