namespace SpeartonCS.Streaming.Compositing.Sequential.Memory;

/// <summary>
/// <see cref="ModernStream"/> of <see cref="Memory{T}"/>[]. Uses strong order from 0 offset to end of array. Non-expandable.
/// </summary>
[Obsolete("To be implemented")]
public class FragmentedMemoryStream : ModernStream
{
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