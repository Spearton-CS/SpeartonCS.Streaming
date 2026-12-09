namespace SpeartonCS.Streaming.Compositing;

/// <summary>
/// <see cref="ModernStream"/> that uses <see cref="BeforeSpillUnderlyingStream"/> until reach <see cref="SpillPosition"/>, then uses <see cref="AfterSpillUnderlyingStream"/>
/// </summary>
[Obsolete("To be implemented")]
public class SpillStream : ModernStream
{
    public Stream BeforeSpillUnderlyingStream { get; }
    public Stream AfterSpillUnderlyingStream { get; }
    public long SpillPosition { get; }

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