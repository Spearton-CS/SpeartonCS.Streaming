namespace SpeartonCS.Streaming.Wrapping;

/// <summary>
/// <see cref="ModernStream"/> from <see cref="UnderlyingStream"/>, but <see cref="UnderlyingStream"/> is got lazy on-demand (first Read or Write)
/// from <see cref="Func{TResult}"/> (<see cref="Stream"/> OR <see cref="Task{TResult}"/> (<see cref="Stream"/>) OR <see cref="ValueTask{TResult}"/> (<see cref="Stream"/>))
/// </summary>
public class LazyStream : ModernStream
{
    public Stream? UnderlyingStream { get; }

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