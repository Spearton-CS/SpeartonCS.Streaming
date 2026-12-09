namespace SpeartonCS.Streaming.Infinite.Fixed;

/// <summary>
/// <see cref="ModernStream"/> that always returns zeroes when reading. Can't write
/// </summary>
public class ZeroStream : ModernStream, IReadableStream<ZeroStream>, IInfiniteStream<ZeroStream>
{
    public static readonly ZeroStream Instance = new();

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;

    public override long Length => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void Flush() { }
    public override Task FlushAsync(CancellationToken cancellationToken) => cancellationToken.IsCancellationRequested ? Task.FromCanceled(cancellationToken) : Task.CompletedTask;

    public override int ReadByte() => 0;
    public override int Read(Span<byte> buffer)
    {
        buffer.Clear();
        return buffer.Length;
    }
    public override void Write(ReadOnlySpan<byte> buffer) => throw new NotSupportedException();
}