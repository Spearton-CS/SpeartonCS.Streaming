namespace SpeartonCS.Streaming.Compositing.Directional;

/// <summary>
/// <see cref="CompositingStream{TInput, TOutput}"/> that writes to <see cref="OutputStream"/>, but reads from <see cref="InputStream"/>
/// </summary>
[Obsolete("To be implemented")]
public class TwoWayStream<TInput, TOutput> : CompositingStream<TInput, TOutput>
    where TInput : Stream
    where TOutput : Stream
{
    public TInput InputStream { get; protected set; }
    public TOutput OutputStream { get; protected set; }

    public override bool CanRead => throw new NotImplementedException();

    public override bool CanSeek => throw new NotImplementedException();

    public override bool CanWrite => throw new NotImplementedException();

    public override long Length => throw new NotImplementedException();

    public override long Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public override IEnumerable<TInput> AsInputEnumerable()
    {
        throw new NotImplementedException();
    }

    public override IEnumerable<TOutput> AsOutputEnumerable()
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