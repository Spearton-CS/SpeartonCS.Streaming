namespace SpeartonCS.Streaming.Compositing;

/// <summary>
/// <see cref="ModernStream"/> of <see cref="Stream"/>[] parallel streams. On read returns result of last <see cref="Stream"/> and reads from each. On write writes to each.
/// </summary>
[Obsolete("To be implemented")]
public class ParallelStream : ModernStream
{
    public Stream[] UnderlyingStreams { get; }
    public virtual bool ParallelReadAllowed { get; }
    public virtual bool ParallelWriteAllowed { get; }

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