namespace SpeartonCS.Streaming.Compositing.Mirrored;

/// <summary>
/// <see cref="CompositingStream{TInput, TOutput}"/> that writes <typeparamref name="TBackup"/> when reads <typeparamref name="TSource"/>.
/// On write uses both <typeparamref name="TSource"/> and <typeparamref name="TBackup"/>
/// </summary>
[Obsolete("To be implemented")]
public class BackupingStream<TSource, TBackup> : CompositingStream<TSource, Stream>
    where TSource : Stream
    where TBackup : Stream
{
    public TSource UnderlyingSourceStream { get; protected set; }
    public TBackup UnderlyingBackupStream { get; protected set; }

    public override bool CanRead => throw new NotImplementedException();

    public override bool CanSeek => throw new NotImplementedException();

    public override bool CanWrite => throw new NotImplementedException();

    public override long Length => throw new NotImplementedException();

    public override long Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public override IEnumerable<TSource> AsInputEnumerable()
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