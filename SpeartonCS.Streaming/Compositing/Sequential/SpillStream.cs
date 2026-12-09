namespace SpeartonCS.Streaming.Compositing.Sequential;

/// <summary>
/// <see cref="CompositingStream{TInput, TOutput}"/> that uses <see cref="BeforeSpillUnderlyingStream"/> until reach <see cref="SpillPosition"/>, then uses <see cref="AfterSpillUnderlyingStream"/>
/// </summary>
[Obsolete("To be implemented")]
public class SpillStream<TBeforeSpill, TAfterSpill> : CompositingStream<Stream, Stream>
    where TBeforeSpill : Stream
    where TAfterSpill : Stream
{
    public TBeforeSpill BeforeSpillUnderlyingStream { get; protected set; }
    public TAfterSpill AfterSpillUnderlyingStream { get; protected set; }
    public long SpillPosition { get; protected set; }

    public override bool CanRead => throw new NotImplementedException();

    public override bool CanSeek => throw new NotImplementedException();

    public override bool CanWrite => throw new NotImplementedException();

    public override long Length => throw new NotImplementedException();

    public override long Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public override IEnumerable<Stream> AsInputEnumerable()
    {
        throw new NotImplementedException();
    }

    public override IEnumerable<Stream> AsOutputEnumerable()
    {
        throw new NotImplementedException();
    }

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