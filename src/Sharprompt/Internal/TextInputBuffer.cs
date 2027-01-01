using System.Text;

namespace Sharprompt.Internal;

/// <summary>
/// Stores editable UTF-16 text and moves or deletes by Unicode text elements and whitespace-delimited words.
/// </summary>
internal class TextInputBuffer
{
    private readonly StringBuilder _inputBuffer = new();
    private int[]? _textElementStarts;

    // Consecutive input stays before the original suffix. Rendering may advance
    // to a grapheme boundary without changing where the next UTF-16 unit goes.
    private int _position;
    private int CursorPosition => GetBoundaryAtOrAfter(_position);

    /// <summary>
    /// The input length in UTF-16 code units rather than terminal columns or Unicode text elements.
    /// </summary>
    public int Length => _inputBuffer.Length;

    /// <summary>
    /// Whether the edit cursor is at the beginning of the input.
    /// </summary>
    public bool IsStart => _position == 0;

    /// <summary>
    /// Whether the edit cursor is at the end of the input.
    /// </summary>
    public bool IsEnd => CursorPosition == _inputBuffer.Length;

    /// <summary>
    /// Inserts a UTF-16 code unit without segmenting a partially entered sequence.
    /// </summary>
    /// <param name="value">The UTF-16 code unit to insert at the cursor.</param>
    public void Insert(char value)
    {
        _inputBuffer.Insert(_position, value);
        _position++;
        _textElementStarts = null;
    }

    /// <summary>
    /// Removes the Unicode text element before the cursor and moves to its start.
    /// </summary>
    public bool Backspace()
    {
        var cursor = CursorPosition;
        return RemoveRange(GetPreviousTextElementStart(cursor), cursor);
    }

    /// <summary>
    /// Removes the Unicode text element at the cursor.
    /// </summary>
    public bool Delete()
    {
        var cursor = CursorPosition;
        return RemoveRange(cursor, GetNextTextElementEnd(cursor));
    }

    /// <summary>
    /// Removes preceding whitespace and the preceding word, moving the cursor to the deletion start.
    /// </summary>
    public bool BackspaceWord()
    {
        var cursor = CursorPosition;
        return RemoveRange(GetPreviousWordStart(cursor), cursor);
    }

    /// <summary>
    /// Removes the following word and its trailing whitespace.
    /// </summary>
    public bool DeleteWord()
    {
        var cursor = CursorPosition;
        return RemoveRange(cursor, GetNextWordEnd(cursor));
    }

    /// <summary>
    /// Removes all input, resets the cursor, and clears cached text-element boundaries.
    /// </summary>
    public void Clear()
    {
        _position = 0;
        _inputBuffer.Clear();
        _textElementStarts = [];
    }

    /// <summary>
    /// Moves to the start of the previous Unicode text element.
    /// </summary>
    public bool MoveBackward() => SetCursor(GetPreviousTextElementStart(CursorPosition));

    /// <summary>
    /// Moves to the end of the next Unicode text element.
    /// </summary>
    public bool MoveForward() => SetCursor(GetNextTextElementEnd(CursorPosition));

    /// <summary>
    /// Skips preceding whitespace and moves to the beginning of the preceding word.
    /// </summary>
    public bool MoveToPreviousWord() => SetCursor(GetPreviousWordStart(CursorPosition));

    /// <summary>
    /// Skips the following word and its trailing whitespace to reach the next word.
    /// </summary>
    public bool MoveToNextWord() => SetCursor(GetNextWordEnd(CursorPosition));

    /// <summary>
    /// Moves the edit cursor to the start without changing the input.
    /// </summary>
    public bool MoveToStart() => SetCursor(0);

    /// <summary>
    /// Moves the edit cursor to the end without changing the input.
    /// </summary>
    public bool MoveToEnd() => SetCursor(_inputBuffer.Length);

    /// <summary>
    /// Returns the input before the edit cursor for rendering.
    /// </summary>
    /// <returns>The text before the edit cursor.</returns>
    public string ToBackwardString() => _inputBuffer.ToString(0, CursorPosition);

    /// <summary>
    /// Returns the input after the edit cursor for rendering.
    /// </summary>
    /// <returns>The text after the edit cursor.</returns>
    public string ToForwardString()
    {
        var cursor = CursorPosition;
        return _inputBuffer.ToString(cursor, Length - cursor);
    }

    /// <summary>
    /// Returns the complete input without changing the edit cursor.
    /// </summary>
    /// <returns>The complete input string.</returns>
    public override string ToString() => _inputBuffer.ToString();

    private int GetPreviousWordStart(int position)
    {
        while (position > 0)
        {
            var start = GetPreviousTextElementStart(position);

            if (!IsWhiteSpace(start, position - start))
            {
                break;
            }

            position = start;
        }

        while (position > 0)
        {
            var start = GetPreviousTextElementStart(position);

            if (IsWhiteSpace(start, position - start))
            {
                break;
            }

            position = start;
        }

        return position;
    }

    private int GetNextWordEnd(int position)
    {
        while (position < _inputBuffer.Length)
        {
            var end = GetNextTextElementEnd(position);

            if (IsWhiteSpace(position, end - position))
            {
                break;
            }

            position = end;
        }

        while (position < _inputBuffer.Length)
        {
            var end = GetNextTextElementEnd(position);

            if (!IsWhiteSpace(position, end - position))
            {
                break;
            }

            position = end;
        }

        return position;
    }

    // Navigation commits the insertion point even when the visible cursor
    // was already at the requested boundary.
    private bool SetCursor(int position)
    {
        var changed = _position != position;
        _position = position;
        return changed;
    }

    private bool RemoveRange(int start, int end)
    {
        if (start == end)
        {
            return SetCursor(start);
        }

        _inputBuffer.Remove(start, end - start);
        _textElementStarts = null;
        _position = GetBoundaryAtOrAfter(start);
        return true;
    }

    // The element containing the preceding code unit ends at the requested
    // position unless the edit joined text across it.
    private int GetBoundaryAtOrAfter(int position) =>
        position == 0 || position == Length ? position : GetNextTextElementEnd(position - 1);

    private int GetPreviousTextElementStart(int position)
    {
        if (position == 0)
        {
            return position;
        }

        var indices = GetTextElementStarts();
        var index = System.Array.BinarySearch(indices, position);

        if (index >= 0)
        {
            return index > 0 ? indices[index - 1] : 0;
        }

        index = ~index;

        return index > 0 ? indices[index - 1] : 0;
    }

    private int GetNextTextElementEnd(int position)
    {
        if (position == Length)
        {
            return position;
        }

        var indices = GetTextElementStarts();
        var index = System.Array.BinarySearch(indices, position);

        if (index >= 0)
        {
            return index + 1 < indices.Length ? indices[index + 1] : _inputBuffer.Length;
        }

        index = ~index;

        return index < indices.Length ? indices[index] : _inputBuffer.Length;
    }

    private bool IsWhiteSpace(int start, int count)
    {
        for (var i = start; i < start + count; i++)
        {
            if (!char.IsWhiteSpace(_inputBuffer[i]))
            {
                return false;
            }
        }

        return true;
    }

    private int[] GetTextElementStarts() =>
        _textElementStarts ??= GraphemeBoundary.GetStarts(_inputBuffer.ToString());
}
