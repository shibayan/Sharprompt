using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using Sharprompt.Internal;

using Xunit;

namespace Sharprompt.Tests;

public class GraphemeBoundaryTests
{
    // https://www.unicode.org/Public/17.0.0/ucd/auxiliary/GraphemeBreakTest.txt
    public static TheoryData<int, string> UnicodeCases()
    {
        var cases = new TheoryData<int, string>();
        using var stream = typeof(GraphemeBoundaryTests).Assembly.GetManifestResourceStream("GraphemeBreakTest.txt")!;
        using var reader = new StreamReader(stream);
        var lineNumber = 0;

        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            var data = line.Split('#', 2)[0].Trim();

            if (data.Length > 0)
            {
                // Some lines in the official suite have identical test vectors.
                cases.Add(lineNumber, data);
            }
        }

        return cases;
    }

    [Theory]
    [MemberData(nameof(UnicodeCases))]
    public void GetStartsMatchesUnicode17(int lineNumber, string data)
    {
        var input = new StringBuilder();
        var starts = new List<int>();

        // Each scalar is preceded by ÷ (break) or × (no break). The final ÷
        // marks the end of the string and is not a text element start.
        var tokens = data.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Assert.True(tokens.Length % 2 == 1 && tokens[^1] == "÷", $"Invalid test vector on line {lineNumber}");

        for (var i = 0; i < tokens.Length - 1; i += 2)
        {
            if (tokens[i] == "÷")
            {
                starts.Add(input.Length);
            }

            input.Append(char.ConvertFromUtf32(Convert.ToInt32(tokens[i + 1], 16)));
        }

        Assert.Equal(starts, GraphemeBoundary.GetStarts(input.ToString()));
    }
}
