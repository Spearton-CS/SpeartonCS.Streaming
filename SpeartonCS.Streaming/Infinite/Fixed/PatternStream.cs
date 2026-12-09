namespace SpeartonCS.Streaming.Infinite.Fixed;

/// <summary>
/// <see cref="ModernStream"/> that always fills <see cref="Pattern"/> (cycled) when reading. Can't write
/// </summary>
[Obsolete("To be implemented")]
public class PatternStream : ModernStream, IReadableStream<PatternStream>, IInfiniteStream<PatternStream>
{
    public ReadOnlyMemory<byte> Pattern { get; }

    public override bool CanRead => throw new NotImplementedException();

    public override bool CanSeek => throw new NotImplementedException();

    public override bool CanWrite => throw new NotImplementedException();

    public override long Length => throw new NotImplementedException();

    public override long Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public override void Flush()
    {
        throw new NotImplementedException();
    }

    public override int Read(Span<byte> buffer)
    {
        throw new NotImplementedException();
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotImplementedException();
    }

    public override void SetLength(long value)
    {
        throw new NotImplementedException();
    }

    public override void Write(ReadOnlySpan<byte> buffer)
    {
        throw new NotImplementedException();
    }
}
