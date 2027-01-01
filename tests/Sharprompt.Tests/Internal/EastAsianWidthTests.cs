using Sharprompt.Internal;

using Xunit;

namespace Sharprompt.Tests;

public class EastAsianWidthTests
{
    [Theory]
    [InlineData("a", 1)]
    [InlineData("abc", 3)]
    [InlineData("あ", 2)]
    [InlineData("あいう", 6)]
    [InlineData("가", 2)]
    [InlineData("\u1100\u1161", 2)] // Decomposed 가
    [InlineData("각", 2)]
    [InlineData("\u1100\u1161\u11A8", 2)] // Decomposed 각
    [InlineData("가\u11A8", 2)] // Partially composed 각
    [InlineData("\u1100\u1100", 4)] // L + L
    [InlineData("\u1100가", 4)] // L + LV
    [InlineData("\u1100각", 4)] // L + LVT
    [InlineData("\u1100\u1100\u1161\u11A8", 4)] // L + decomposed 각
    [InlineData("\u1100가\u11A8", 4)] // L + partially composed 각
    [InlineData("a\u1100\u1161\u11A8\u1100\u1161!", 6)]
    [InlineData("\u0D4E\u1100\u1161", 3)] // Visible Prepend before a syllable
    [InlineData("\u1161", 1)] // Standalone vowel
    [InlineData("\u11A8", 1)] // Standalone trailing consonant
    [InlineData("\u1100\U00016D63", 3)] // Non-Hangul character with the V break property
    [InlineData("𩸽", 2)]
    [InlineData("𩸽𠈻𠮷", 6)]
    [InlineData("🍣", 2)]
    [InlineData("🍣🍖🥂", 6)]
    [InlineData("aあ𩸽🍣", 7)]
    [InlineData("\u200D", 0)]
    [InlineData("❤️", 2)]
    [InlineData("👍🏻", 2)]
    [InlineData("1️⃣", 2)]
    [InlineData("🇯🇵", 2)]
    [InlineData("👩‍💻", 2)]
    [InlineData("👨‍👩‍👧‍👦", 2)]
    [InlineData("\U0001F6D8", 2)] // Landslide
    [InlineData("\U0001FA8A", 2)] // Trombone
    [InlineData("\U0001FA8E", 2)] // Treasure chest
    [InlineData("\U0001FAC8", 2)] // Hairy creature
    [InlineData("\U0001FACD", 2)] // Orca
    [InlineData("\u0D4E\U0001FACD", 3)]
    [InlineData("\u0D4E👩‍💻", 3)]
    [InlineData("\u0D4E❤️", 3)]
    [InlineData("\U0001FAEA", 2)] // Distorted face
    [InlineData("\U0001FAEF", 2)] // Fight cloud
    [InlineData("\U0001FAEB", 1)] // Reserved, just outside a wide range
    [InlineData("\U00016FF2\U00018DF2", 4)]
    [InlineData("\U00018DF3", 1)]
    [InlineData("\u2630", 2)]
    [InlineData("Ω", 1)]
    [InlineData("\u1AE0", 0)]
    [InlineData("a\u1AE0", 1)]
    [InlineData("a\u200D", 1)]
    [InlineData("❤\uFE0E", 1)]
    [InlineData("🙂\u200D↔️", 2)]
    public void GetWidth(string value, int width)
    {
        Assert.Equal(width, value.GetWidth());
    }
}
