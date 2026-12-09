namespace SpeartonCS.Streaming.Wrapping;

/// <summary>
/// <see cref="ModernStream"/> that counts <see cref="BytesRead"/> and <see cref="BytesWrite"/> in <see cref="UnderlyingStream"/>
/// </summary>
[Obsolete("To be implemented")]
public class CountingStream : ModernStream
{
    public CountingStream(Stream underlying)
    {

    }

    public Stream UnderlyingStream { get; }
    public virtual long BytesRead { get; protected set; }
    public virtual long BytesWrite { get; protected set; }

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