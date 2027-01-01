using Sharprompt.Internal;

using Xunit;

namespace Sharprompt.Tests;

public class TextInputBufferTests
{
    [Theory]
    [InlineData("a", 1)]
    [InlineData("abc", 3)]
    [InlineData("あ", 1)]
    [InlineData("あいう", 3)]
    [InlineData("𩸽", 2)]
    [InlineData("𩸽𠈻𠮷", 6)]
    [InlineData("🍣", 2)]
    [InlineData("🍣🍖🥂", 6)]
    [InlineData("aあ𩸽🍣", 6)]
    public void Insert(string value, int length)
    {
        var textInputBuffer = new TextInputBuffer();

        foreach (var c in value)
        {
            textInputBuffer.Insert(c);
        }

        Assert.Equal(length, textInputBuffer.Length);
        Assert.Equal(value, textInputBuffer.ToString());
    }

    [Theory]
    [InlineData("abc", "ab")]
    [InlineData("あいう", "あい")]
    [InlineData("𩸽𠈻𠮷", "𩸽𠈻")]
    [InlineData("🍣🍖🥂", "🍣🍖")]
    [InlineData("aあ𩸽🍣", "aあ𩸽")]
    [InlineData("👩‍💻", "")]
    [InlineData("a👩‍💻", "a")]
    [InlineData("ab\u1AE0", "a")]
    [InlineData("a\u0915\u094D\u0937", "a")]
    [InlineData("a\U0001FACD", "a")]
    public void Backspace(string value, string substring)
    {
        var textInputBuffer = new TextInputBuffer();

        foreach (var c in value)
        {
            textInputBuffer.Insert(c);
        }

        textInputBuffer.Backspace();

        Assert.Equal(substring, textInputBuffer.ToString());
        Assert.Equal(substring, textInputBuffer.ToBackwardString());
        Assert.Equal(string.Empty, textInputBuffer.ToForwardString());
    }

    [Theory]
    [InlineData("abc", "bc")]
    [InlineData("あいう", "いう")]
    [InlineData("𩸽𠈻𠮷", "𠈻𠮷")]
    [InlineData("🍣🍖🥂", "🍖🥂")]
    [InlineData("aあ𩸽🍣", "あ𩸽🍣")]
    [InlineData("👩‍💻", "")]
    [InlineData("👩‍💻a", "a")]
    [InlineData("b\u1AE0a", "a")]
    [InlineData("🇯🇵🇺🇸", "🇺🇸")]
    public void Delete(string value, string substring)
    {
        var textInputBuffer = new TextInputBuffer();

        foreach (var c in value)
        {
            textInputBuffer.Insert(c);
        }

        textInputBuffer.MoveToStart();

        textInputBuffer.Delete();

        Assert.Equal(substring, textInputBuffer.ToString());
        Assert.Equal(string.Empty, textInputBuffer.ToBackwardString());
        Assert.Equal(substring, textInputBuffer.ToForwardString());
    }

    [Theory]
    [InlineData("abc", "ab", "c")]
    [InlineData("あいう", "あい", "う")]
    [InlineData("𩸽𠈻𠮷", "𩸽𠈻", "𠮷")]
    [InlineData("🍣🍖🥂", "🍣🍖", "🥂")]
    [InlineData("aあ𩸽🍣", "aあ𩸽", "🍣")]
    [InlineData("a👩‍💻", "a", "👩‍💻")]
    public void MoveBackward(string value, string backward, string forward)
    {
        var textInputBuffer = new TextInputBuffer();

        foreach (var c in value)
        {
            textInputBuffer.Insert(c);
        }

        textInputBuffer.MoveBackward();

        Assert.Equal(backward, textInputBuffer.ToBackwardString());
        Assert.Equal(forward, textInputBuffer.ToForwardString());
    }

    [Theory]
    [InlineData("abc", "a", "bc")]
    [InlineData("あいう", "あ", "いう")]
    [InlineData("𩸽𠈻𠮷", "𩸽", "𠈻𠮷")]
    [InlineData("🍣🍖🥂", "🍣", "🍖🥂")]
    [InlineData("aあ𩸽🍣", "a", "あ𩸽🍣")]
    [InlineData("👩‍💻a", "👩‍💻", "a")]
    public void MoveForward(string value, string backward, string forward)
    {
        var textInputBuffer = new TextInputBuffer();

        foreach (var c in value)
        {
            textInputBuffer.Insert(c);
        }

        textInputBuffer.MoveToStart();

        textInputBuffer.MoveForward();

        Assert.Equal(backward, textInputBuffer.ToBackwardString());
        Assert.Equal(forward, textInputBuffer.ToForwardString());
    }

    [Theory]
    [InlineData("_abc", "", "abc")]
    [InlineData("a_bc", "", "abc")]
    [InlineData("abc_", "", "abc")]
    [InlineData("_あいう", "", "あいう")]
    [InlineData("あ_いう", "", "あいう")]
    [InlineData("あいう_", "", "あいう")]
    [InlineData("_𩸽𠈻𠮷", "", "𩸽𠈻𠮷")]
    [InlineData("𩸽_𠈻𠮷", "", "𩸽𠈻𠮷")]
    [InlineData("𩸽𠈻𠮷_", "", "𩸽𠈻𠮷")]
    [InlineData("_🍣🍖🥂", "", "🍣🍖🥂")]
    [InlineData("🍣_🍖🥂", "", "🍣🍖🥂")]
    [InlineData("🍣🍖🥂_", "", "🍣🍖🥂")]
    [InlineData("_aあ𩸽🍣", "", "aあ𩸽🍣")]
    [InlineData("a_あ𩸽🍣", "", "aあ𩸽🍣")]
    [InlineData("aあ_𩸽🍣", "", "aあ𩸽🍣")]
    [InlineData("aあ𩸽_🍣", "", "aあ𩸽🍣")]
    [InlineData("aあ𩸽🍣_", "", "aあ𩸽🍣")]
    [InlineData("_ abc def ", "", " abc def ")]
    [InlineData(" _abc def ", "", " abc def ")]
    [InlineData(" a_bc def ", " ", "abc def ")]
    [InlineData(" abc_ def ", " ", "abc def ")]
    [InlineData(" abc _def ", " ", "abc def ")]
    [InlineData(" abc d_ef ", " abc ", "def ")]
    [InlineData(" abc def_ ", " abc ", "def ")]
    [InlineData(" abc def _", " abc ", "def ")]
    public void MoveToPreviousWord(string value, string backward, string forward)
    {
        var textInputBuffer = CreateTextInputBuffer(value);

        textInputBuffer.MoveToPreviousWord();

        Assert.Equal(backward, textInputBuffer.ToBackwardString());
        Assert.Equal(forward, textInputBuffer.ToForwardString());
    }

    [Theory]
    [InlineData("_abc", "abc", "")]
    [InlineData("a_bc", "abc", "")]
    [InlineData("abc_", "abc", "")]
    [InlineData("_あいう", "あいう", "")]
    [InlineData("あ_いう", "あいう", "")]
    [InlineData("あいう_", "あいう", "")]
    [InlineData("_𩸽𠈻𠮷", "𩸽𠈻𠮷", "")]
    [InlineData("𩸽_𠈻𠮷", "𩸽𠈻𠮷", "")]
    [InlineData("𩸽𠈻𠮷_", "𩸽𠈻𠮷", "")]
    [InlineData("_🍣🍖🥂", "🍣🍖🥂", "")]
    [InlineData("🍣_🍖🥂", "🍣🍖🥂", "")]
    [InlineData("🍣🍖🥂_", "🍣🍖🥂", "")]
    [InlineData("_aあ𩸽🍣", "aあ𩸽🍣", "")]
    [InlineData("a_あ𩸽🍣", "aあ𩸽🍣", "")]
    [InlineData("aあ_𩸽🍣", "aあ𩸽🍣", "")]
    [InlineData("aあ𩸽_🍣", "aあ𩸽🍣", "")]
    [InlineData("aあ𩸽🍣_", "aあ𩸽🍣", "")]
    [InlineData("_ abc def ", " ", "abc def ")]
    [InlineData(" _abc def ", " abc ", "def ")]
    [InlineData(" a_bc def ", " abc ", "def ")]
    [InlineData(" abc_ def ", " abc ", "def ")]
    [InlineData(" abc _def ", " abc def ", "")]
    [InlineData(" abc d_ef ", " abc def ", "")]
    [InlineData(" abc def_ ", " abc def ", "")]
    [InlineData(" abc def _", " abc def ", "")]
    public void MoveToNextWord(string value, string backward, string forward)
    {
        var textInputBuffer = CreateTextInputBuffer(value);

        textInputBuffer.MoveToNextWord();

        Assert.Equal(backward, textInputBuffer.ToBackwardString());
        Assert.Equal(forward, textInputBuffer.ToForwardString());
    }

    [Theory]
    [InlineData("_abc", "", "abc")]
    [InlineData("a_bc", "", "bc")]
    [InlineData("abc_", "", "")]
    [InlineData("_あいう", "", "あいう")]
    [InlineData("あ_いう", "", "いう")]
    [InlineData("あいう_", "", "")]
    [InlineData("_𩸽𠈻𠮷", "", "𩸽𠈻𠮷")]
    [InlineData("𩸽_𠈻𠮷", "", "𠈻𠮷")]
    [InlineData("𩸽𠈻𠮷_", "", "")]
    [InlineData("_🍣🍖🥂", "", "🍣🍖🥂")]
    [InlineData("🍣_🍖🥂", "", "🍖🥂")]
    [InlineData("🍣🍖🥂_", "", "")]
    [InlineData("_aあ𩸽🍣", "", "aあ𩸽🍣")]
    [InlineData("a_あ𩸽🍣", "", "あ𩸽🍣")]
    [InlineData("aあ_𩸽🍣", "", "𩸽🍣")]
    [InlineData("aあ𩸽_🍣", "", "🍣")]
    [InlineData("aあ𩸽🍣_", "", "")]
    [InlineData("a👩‍💻_", "", "")]
    [InlineData("_ abc def ", "", " abc def ")]
    [InlineData(" _abc def ", "", "abc def ")]
    [InlineData(" a_bc def ", " ", "bc def ")]
    [InlineData(" abc_ def ", " ", " def ")]
    [InlineData(" abc _def ", " ", "def ")]
    [InlineData(" abc d_ef ", " abc ", "ef ")]
    [InlineData(" abc def_ ", " abc ", " ")]
    [InlineData(" abc def _", " abc ", "")]
    public void BackspaceWord(string value, string backward, string forward)
    {
        var textInputBuffer = CreateTextInputBuffer(value);

        textInputBuffer.BackspaceWord();

        Assert.Equal(backward, textInputBuffer.ToBackwardString());
        Assert.Equal(forward, textInputBuffer.ToForwardString());
    }

    [Theory]
    [InlineData("_abc", "", "")]
    [InlineData("a_bc", "a", "")]
    [InlineData("abc_", "abc", "")]
    [InlineData("_あいう", "", "")]
    [InlineData("あ_いう", "あ", "")]
    [InlineData("あいう_", "あいう", "")]
    [InlineData("_𩸽𠈻𠮷", "", "")]
    [InlineData("𩸽_𠈻𠮷", "𩸽", "")]
    [InlineData("𩸽𠈻𠮷_", "𩸽𠈻𠮷", "")]
    [InlineData("_🍣🍖🥂", "", "")]
    [InlineData("🍣_🍖🥂", "🍣", "")]
    [InlineData("🍣🍖🥂_", "🍣🍖🥂", "")]
    [InlineData("_aあ𩸽🍣", "", "")]
    [InlineData("a_あ𩸽🍣", "a", "")]
    [InlineData("aあ_𩸽🍣", "aあ", "")]
    [InlineData("aあ𩸽_🍣", "aあ𩸽", "")]
    [InlineData("aあ𩸽🍣_", "aあ𩸽🍣", "")]
    [InlineData("_ abc def ", "", "abc def ")]
    [InlineData(" _abc def ", " ", "def ")]
    [InlineData(" a_bc def ", " a", "def ")]
    [InlineData(" abc_ def ", " abc", "def ")]
    [InlineData(" abc _def ", " abc ", "")]
    [InlineData(" abc d_ef ", " abc d", "")]
    [InlineData(" abc def_ ", " abc def", "")]
    [InlineData(" abc def _", " abc def ", "")]
    public void DeleteWord(string value, string backward, string forward)
    {
        var textInputBuffer = CreateTextInputBuffer(value);

        textInputBuffer.DeleteWord();

        Assert.Equal(backward, textInputBuffer.ToBackwardString());
        Assert.Equal(forward, textInputBuffer.ToForwardString());
    }

    [Fact]
    public void Clear()
    {
        var textInputBuffer = CreateTextInputBuffer("ab_cd");

        textInputBuffer.Clear();

        Assert.Equal(0, textInputBuffer.Length);
        Assert.True(textInputBuffer.IsStart);
        Assert.True(textInputBuffer.IsEnd);
        Assert.Equal(string.Empty, textInputBuffer.ToString());
    }

    [Fact]
    public void MoveToStart()
    {
        var textInputBuffer = new TextInputBuffer();

        foreach (var c in "abc")
        {
            textInputBuffer.Insert(c);
        }

        textInputBuffer.MoveToStart();

        Assert.True(textInputBuffer.IsStart);
        Assert.False(textInputBuffer.IsEnd);
        Assert.Equal(string.Empty, textInputBuffer.ToBackwardString());
        Assert.Equal("abc", textInputBuffer.ToForwardString());
    }

    [Theory]
    [InlineData("abc", "abXc")]
    [InlineData("あいう", "あいXう")]
    [InlineData("🍣🍖🥂", "🍣🍖X🥂")]
    public void MoveToEnd(string value, string expected)
    {
        var textInputBuffer = new TextInputBuffer();

        foreach (var c in value)
        {
            textInputBuffer.Insert(c);
        }

        textInputBuffer.MoveBackward();
        textInputBuffer.Insert('X');
        textInputBuffer.MoveToEnd();

        Assert.False(textInputBuffer.IsStart);
        Assert.True(textInputBuffer.IsEnd);
        Assert.Equal(expected, textInputBuffer.ToString());
        Assert.Equal(expected, textInputBuffer.ToBackwardString());
        Assert.Equal(string.Empty, textInputBuffer.ToForwardString());
    }

    [Theory]
    [InlineData("क_ष!", '\u094D', "क्ष")]
    [InlineData("👩_💻!", '\u200D', "👩‍💻")]
    public void InsertMovesPastMergedCluster(string value, char inserted, string cluster)
    {
        var buffer = CreateTextInputBuffer(value);

        buffer.Insert(inserted);

        Assert.Equal(cluster, buffer.ToBackwardString());
        Assert.Equal("!", buffer.ToForwardString());
        buffer.Backspace();
        Assert.Equal("!", buffer.ToString());
    }

    [Theory]
    [InlineData("_🇯🇵!", "🇺🇸")]
    [InlineData("a_💻!", "👩‍🔧")]
    [InlineData("_ष!", "क्x")]
    [InlineData("_\u1161!", "\u1100\u1102")]
    public void ConsecutiveInsertsPreserveExistingText(string value, string inserted)
    {
        var buffer = CreateTextInputBuffer(value);
        var prefix = buffer.ToBackwardString();
        var suffix = buffer.ToForwardString();

        foreach (var c in inserted)
        {
            buffer.Insert(c);
            prefix += c;
            Assert.Equal(prefix + suffix, buffer.ToBackwardString() + buffer.ToForwardString());
        }
    }

    [Fact]
    public void BufferedInsertBeforeSuffixDefersGraphemeParsing()
    {
        var buffer = CreateTextInputBuffer("_!");
        var pasted = new string('a', 1024);

        var before = System.GC.GetAllocatedBytesForCurrentThread();
        foreach (var c in pasted)
        {
            buffer.Insert(c);
        }
        var allocated = System.GC.GetAllocatedBytesForCurrentThread() - before;

        // Allow ample buffer growth, but catch rebuilding the full index on every insert.
        Assert.True(allocated < 1024 * 1024, $"Inserting 1024 characters allocated {allocated} bytes.");
        Assert.Equal(pasted, buffer.ToBackwardString());
        Assert.Equal("!", buffer.ToForwardString());
    }

    [Fact]
    public void EmptyBufferReportsUnhandledNavigationAndDeletion()
    {
        var buffer = new TextInputBuffer();

        Assert.False(buffer.MoveToStart());
        Assert.False(buffer.MoveToEnd());
        Assert.False(buffer.MoveForward());
        Assert.False(buffer.MoveBackward());
        Assert.False(buffer.MoveToNextWord());
        Assert.False(buffer.MoveToPreviousWord());
        Assert.False(buffer.Backspace());
        Assert.False(buffer.BackspaceWord());
        Assert.False(buffer.Delete());
        Assert.False(buffer.DeleteWord());
    }

    [Fact]
    public void FlagInsertionKeepsCursorBetweenFlags()
    {
        var buffer = CreateTextInputBuffer("_🇯🇵!");

        foreach (var c in "🇺🇸")
        {
            buffer.Insert(c);
        }

        Assert.Equal("🇺🇸", buffer.ToBackwardString());
        Assert.Equal("🇯🇵!", buffer.ToForwardString());
        buffer.Backspace();
        buffer.Insert('x');
        Assert.Equal("x🇯🇵!", buffer.ToString());
    }

    [Fact]
    public void MovingAfterInsertionEndsConsecutiveInput()
    {
        var buffer = CreateTextInputBuffer("क_ष!");
        buffer.Insert('\u094D');
        buffer.MoveForward();
        buffer.Insert('x');

        Assert.Equal("क्ष!x", buffer.ToString());
    }

    [Fact]
    public void InsertSurrogatePairBeforeCombiningMark()
    {
        var buffer = CreateTextInputBuffer("_\u0301!");

        foreach (var c in "🍣")
        {
            buffer.Insert(c);
        }

        Assert.Equal("🍣\u0301", buffer.ToBackwardString());
        Assert.Equal("!", buffer.ToForwardString());
    }

    [Theory]
    [InlineData("क्x_ष!", true)]
    [InlineData("क्_xष!", false)]
    public void RemovalMovesPastMergedCluster(string value, bool backspace)
    {
        var buffer = CreateTextInputBuffer(value);

        if (backspace)
        {
            buffer.Backspace();
        }
        else
        {
            buffer.Delete();
        }

        Assert.Equal("क्ष", buffer.ToBackwardString());
        Assert.Equal("!", buffer.ToForwardString());
        buffer.Insert('x');
        Assert.Equal("क्षx!", buffer.ToString());
        buffer.Backspace();
        buffer.MoveBackward();
        buffer.Delete();
        Assert.Equal("!", buffer.ToString());
    }

    [Fact]
    public void DeleteWordMovesPastMergedCluster()
    {
        var buffer = CreateTextInputBuffer("क्_x ष!");

        buffer.DeleteWord();

        Assert.Equal("क्ष", buffer.ToBackwardString());
        Assert.Equal("!", buffer.ToForwardString());
    }

    private static TextInputBuffer CreateTextInputBuffer(string value)
    {
        var textInputBuffer = new TextInputBuffer();
        var cursor = value.IndexOf('_');

        foreach (var c in value.Remove(cursor, 1))
        {
            textInputBuffer.Insert(c);
        }

        while (textInputBuffer.ToBackwardString().Length > cursor)
        {
            textInputBuffer.MoveBackward();
        }

        Assert.Equal(value[..cursor], textInputBuffer.ToBackwardString());
        Assert.Equal(value[(cursor + 1)..], textInputBuffer.ToForwardString());
        return textInputBuffer;
    }
}
