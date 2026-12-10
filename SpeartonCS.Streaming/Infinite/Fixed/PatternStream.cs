using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Infinite.Fixed;

/// <summary>
/// <see cref="ModernStream"/> that always fills <see cref="Pattern"/> (cycled) when reading. Can't write
/// </summary>
public class PatternStream : ModernStream, IReadableStream<PatternStream>, IInfiniteStream<PatternStream>
{
    public PatternStream(ReadOnlyMemory<byte> pattern) => Pattern = pattern;

    /// <summary>
    /// No-element patterns (<see cref="Stream.Null"/> behaviour)
    /// </summary>
    public static readonly PatternStream
        Empty = new(ReadOnlyMemory<byte>.Empty);
    /// <summary>
    /// Single-element patterns
    /// </summary>
    public static readonly PatternStream
        Zero = new(new byte[] {0}),
        One = new(new byte[] {1}),
        Max = new(new byte[] {255});

    public ReadOnlyMemory<byte> Pattern { get; protected set; }
    public int PatternReadOffset { get; protected set; }

    #region Properties

    /// <inheritdoc/>
    public override bool CanRead
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => true;
    }
    /// <inheritdoc/>
    public override bool CanSeek
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => false;
    }
    /// <inheritdoc/>
    public override bool CanWrite
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => false;
    }

    /// <inheritdoc/>
    public override long Length => throw new NotSupportedException();
    /// <inheritdoc/>
    public override void SetLength(long value) => throw new NotSupportedException();

    /// <inheritdoc/>
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    /// <inheritdoc/>
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    #endregion

    #region Manage

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Flush() { }

    #endregion

    /// <inheritdoc/>
    public override int Read(Span<byte> buffer)
    {
        ReadOnlySpan<byte> pattern = Pattern.Span;
        if (buffer.Length > 0 && pattern.Length > 0)
        {
            ReadOnlySpan<byte> slice;
            int bufferOffset = 0, patternOffset = PatternReadOffset;
            if (patternOffset > 0)
            {
                slice = pattern[patternOffset..];
                if (slice.Length >= buffer.Length)
                {
                    slice[..buffer.Length].CopyTo(buffer);
                    patternOffset = 0;
                    bufferOffset = buffer.Length;
                }
                else
                {
                    slice.CopyTo(buffer);
                    patternOffset += buffer.Length;
                    bufferOffset += slice.Length;
                }
            }
            slice = pattern;
            while (bufferOffset < buffer.Length)
            {
                int left = buffer.Length - bufferOffset;
                if (left < pattern.Length) //True only once or never
                {
                    slice = pattern[..left];
                    patternOffset += left;
                }
                slice.CopyTo(buffer[bufferOffset..]);
                bufferOffset += slice.Length;
            }
            PatternReadOffset = patternOffset;
            return buffer.Length;
        }
        else
            return 0;
    }

    /// <inheritdoc/>
    public override void Write(ReadOnlySpan<byte> buffer) => throw new NotSupportedException();
}