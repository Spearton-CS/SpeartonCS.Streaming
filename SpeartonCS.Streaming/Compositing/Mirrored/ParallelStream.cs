namespace SpeartonCS.Streaming.Compositing.Mirrored;

/// <summary>
/// <see cref="CompositingStream{TInput, TOutput}"/> of <see cref="UnderlyingStreams"/> parallel streams. On read returns result of last <typeparamref name="TParallel"/> and reads from each. On write writes to each.
/// </summary>
[Obsolete("To be implemented")]
public class ParallelStream<TParallel> : CompositingStream<TParallel, TParallel>
    where TParallel : Stream
{
    public TParallel[] UnderlyingStreams { get; protected set; }
    public bool ParallelReadAllowed { get; protected set; }
    public bool ParallelWriteAllowed { get; protected set; }

    public override bool CanRead => throw new NotImplementedException();

    public override bool CanSeek => throw new NotImplementedException();

    public override bool CanWrite => throw new NotImplementedException();

    public override long Length => throw new NotImplementedException();

    public override long Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public override IEnumerable<TParallel> AsInputEnumerable() => UnderlyingStreams;
    public override IEnumerable<TParallel> AsOutputEnumerable() => UnderlyingStreams;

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