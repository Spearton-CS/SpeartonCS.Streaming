namespace SpeartonCS.Streaming.Infinite;

/// <summary>
/// <see cref="ModernStream"/> that always returns fills <see cref="FillByte"/> when reading. Can't write
/// </summary>
[Obsolete("To be implemented")]
public class FillStream : ModernStream, IReadableStream<FillStream>, IInfiniteStream<FillStream>
{
    public byte FillByte { get; }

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