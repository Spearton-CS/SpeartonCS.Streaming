namespace SpeartonCS.Streaming.Wrapping;

/// <summary>
/// <see cref="ModernStream"/> wrapping <see cref="UnderlyingStream"/> and keeps it open anyway, but remembers if THAT WRAPPER was closed.
/// </summary>
public class LeaveOpenStream : ModernStream
{
    public LeaveOpenStream(Stream underlying)
    {
        ArgumentNullException.ThrowIfNull(underlying, nameof(underlying));
        UnderlyingStream = underlying;
    }

    public Stream UnderlyingStream { get; }
    public virtual bool WrapperClosed { get; set; }

    public override void Close() => WrapperClosed = true;
    protected override void Dispose(bool disposing) => WrapperClosed = true;
    public override ValueTask DisposeAsync()
    {
        WrapperClosed = true;
        return ValueTask.CompletedTask;
    }

    public override bool CanRead => !WrapperClosed && UnderlyingStream.CanRead;
    public override bool CanSeek => !WrapperClosed && UnderlyingStream.CanSeek;
    public override bool CanWrite => !WrapperClosed && UnderlyingStream.CanWrite;

    public override bool CanTimeout => !WrapperClosed && UnderlyingStream.CanTimeout;
    public override int ReadTimeout
    {
        get => WrapperClosed ? throw new ObjectDisposedException(nameof(LeaveOpenStream)) : UnderlyingStream.ReadTimeout;
        set
        {
            if (WrapperClosed)
                throw new ObjectDisposedException(nameof(LeaveOpenStream));
            UnderlyingStream.ReadTimeout = value;
        }
    }
    public override int WriteTimeout
    {
        get => WrapperClosed ? throw new ObjectDisposedException(nameof(LeaveOpenStream)) : UnderlyingStream.WriteTimeout;
        set
        {
            if (WrapperClosed)
                throw new ObjectDisposedException(nameof(LeaveOpenStream));
            UnderlyingStream.WriteTimeout = value;
        }
    }

    public override long Length => WrapperClosed ? throw new ObjectDisposedException(nameof(LeaveOpenStream)) : UnderlyingStream.Length;
    public override void SetLength(long value)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        UnderlyingStream.SetLength(value);
    }
    public override long Position
    {
        get => WrapperClosed ? throw new ObjectDisposedException(nameof(LeaveOpenStream)) : UnderlyingStream.Position;
        set
        {
            if (WrapperClosed)
                throw new ObjectDisposedException(nameof(LeaveOpenStream));
            UnderlyingStream.Position = value;
        }
    }
    public override long Seek(long offset, SeekOrigin origin)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.Seek(offset, origin);
    }

    public override void Flush()
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        UnderlyingStream.Flush();
    }
    public override Task FlushAsync(CancellationToken cancellationToken)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.FlushAsync(cancellationToken);
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.Read(buffer, offset, count);
    }
    public override void Write(byte[] buffer, int offset, int count)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        UnderlyingStream.Write(buffer, offset, count);
    }

    public override int Read(Span<byte> buffer)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.Read(buffer);
    }
    public override void Write(ReadOnlySpan<byte> buffer)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        UnderlyingStream.Write(buffer);
    }

    public override int ReadByte()
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.ReadByte();
    }
    public override void WriteByte(byte value)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        UnderlyingStream.WriteByte(value);
    }

    public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.BeginRead(buffer, offset, count, callback, state);
    }
    public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.BeginWrite(buffer, offset, count, callback, state);
    }

    public override int EndRead(IAsyncResult asyncResult)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.EndRead(asyncResult);
    }
    public override void EndWrite(IAsyncResult asyncResult)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        UnderlyingStream.EndWrite(asyncResult);
    }

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.ReadAsync(buffer, offset, count, cancellationToken);
    }
    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.WriteAsync(buffer, offset, count, cancellationToken);
    }

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.ReadAsync(buffer, cancellationToken);
    }
    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.WriteAsync(buffer, cancellationToken);
    }

    public override void CopyTo(Stream destination, int bufferSize)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        UnderlyingStream.CopyTo(destination, bufferSize);
    }
    public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream));
        return UnderlyingStream.CopyToAsync(destination, bufferSize, cancellationToken);
    }
}