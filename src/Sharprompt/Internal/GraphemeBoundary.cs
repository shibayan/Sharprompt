using System.Collections.Generic;
using System.Text;

using static Sharprompt.Internal.UnicodeData;

namespace Sharprompt.Internal;

/// <summary>
/// Tracks extended grapheme clusters according to Unicode 17 UAX #29, section 3.1.
/// </summary>
internal struct GraphemeBoundary
{
    private Break _previous;
    private bool _hasPrevious;
    private bool _oddRegionalIndicators;
    private bool _afterPictograph;
    private bool _afterPictographJoiner;
    private Indic _conjunct;

    internal static int[] GetStarts(string value)
    {
        var starts = new List<int>();
        var boundary = new GraphemeBoundary();
        var offset = 0;

        foreach (var rune in value.EnumerateRunes())
        {
            if (boundary.Advance(Lookup(rune.Value)))
            {
                starts.Add(offset);
            }

            offset += rune.Utf16SequenceLength;
        }

        return starts.ToArray();
    }

    // Returns true at the start of each cluster, including the first.
    internal bool Advance(Range current)
    {
        var startsCluster = !_hasPrevious || ShouldBreak(current);
        _hasPrevious = true;
        _previous = current.Boundary;
        _oddRegionalIndicators = current.Boundary == Break.RegionalIndicator && !_oddRegionalIndicators;
        _afterPictographJoiner = _afterPictograph && current.Boundary == Break.ZWJ;
        _afterPictograph = current.Pictographic || (_afterPictograph && current.Boundary == Break.Extend);

        // GB9c needs a consonant and at least one linker, ignoring intervening extends.
        _conjunct = current.Conjunct switch
        {
            Indic.Consonant => Indic.Consonant,
            Indic.Extend => _conjunct,
            Indic.Linker when _conjunct != Indic.None => Indic.Linker,
            _ => Indic.None
        };

        return startsCluster;
    }

    private readonly bool ShouldBreak(Range current) => (_previous, current.Boundary) switch
    {
        (Break.CR, Break.LF) => false, // GB3
        (Break.Control or Break.CR or Break.LF, _) => true, // GB4
        (_, Break.Control or Break.CR or Break.LF) => true, // GB5
        (Break.L, Break.L or Break.V or Break.LV or Break.LVT) => false, // GB6
        (Break.LV or Break.V, Break.V or Break.T) => false, // GB7
        (Break.LVT or Break.T, Break.T) => false, // GB8
        (_, Break.Extend or Break.ZWJ or Break.SpacingMark) => false, // GB9, GB9a
        (Break.Prepend, _) => false, // GB9b
        _ when _conjunct == Indic.Linker && current.Conjunct == Indic.Consonant => false, // GB9c
        _ when _afterPictographJoiner && current.Pictographic => false, // GB11
        (_, Break.RegionalIndicator) when _oddRegionalIndicators => false, // GB12, GB13
        _ => true // GB999
    };
}
