using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Wrapping.Handling;

/// <summary>
/// <see cref="WrappingStream{TUnderlying}"/> that keeps <see cref="WrappingStream{TUnderlying}.UnderlyingStream"/> open anyway, but remembers if THAT WRAPPER was closed.
/// </summary>
public class LeaveOpenStream<TUnderlying> : WrappingStream<TUnderlying>, IWrappingStream<LeaveOpenStream<TUnderlying>, TUnderlying>
    where TUnderlying : Stream
{
    public LeaveOpenStream(TUnderlying underlying) : base(underlying ?? throw new ArgumentNullException(nameof(underlying))) { }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public static LeaveOpenStream<TUnderlying> Wrap(TUnderlying underlying) => new(underlying);

    public bool WrapperClosed { get; set; }

    #region LeaveOpen

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Close() => WrapperClosed = true;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    protected override void Dispose(bool disposing) => WrapperClosed = true;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask DisposeAsync()
    {
        WrapperClosed = true;
        return ValueTask.CompletedTask;
    }

    #endregion

    #region Properties

    /// <inheritdoc/>
    public override bool CanRead
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => !WrapperClosed && UnderlyingStream.CanRead;
    }
    /// <inheritdoc/>
    public override bool CanSeek
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => !WrapperClosed && UnderlyingStream.CanSeek;
    }
    /// <inheritdoc/>
    public override bool CanWrite
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => !WrapperClosed && UnderlyingStream.CanWrite;
    }
    /// <inheritdoc/>
    public override bool CanTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => !WrapperClosed && UnderlyingStream.CanTimeout;
    }

    /// <inheritdoc/>
    public override int ReadTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => WrapperClosed ? throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>)) : UnderlyingStream.ReadTimeout;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set
        {
            if (WrapperClosed)
                throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>));
            UnderlyingStream.ReadTimeout = value;
        }
    }
    /// <inheritdoc/>
    public override int WriteTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => WrapperClosed ? throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>)) : UnderlyingStream.WriteTimeout;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set
        {
            if (WrapperClosed)
                throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>));
            UnderlyingStream.WriteTimeout = value;
        }
    }

    /// <inheritdoc/>
    public override long Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => WrapperClosed ? throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>)) : UnderlyingStream.Length;
    }
    /// <inheritdoc/>
    public override long Position
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => WrapperClosed ? throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>)) : UnderlyingStream.Position;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set
        {
            if (WrapperClosed)
                throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>));
            UnderlyingStream.Position = value;
        }
    }

    #endregion

    #region Manage

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void SetLength(long value)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>));
        UnderlyingStream.SetLength(value);
    }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override long Seek(long offset, SeekOrigin origin)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>));
        return UnderlyingStream.Seek(offset, origin);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Flush()
    {
        if (WrapperClosed)
            return;
        UnderlyingStream.Flush();
    }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override Task FlushAsync(CancellationToken cancellationToken)
    {
        if (WrapperClosed)
            return Task.CompletedTask;
        return UnderlyingStream.FlushAsync(cancellationToken);
    }

    #endregion

    #region Read

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int Read(Span<byte> buffer)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>));
        return UnderlyingStream.Read(buffer);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>));
        return UnderlyingStream.ReadAsync(buffer, cancellationToken);
    }

    #endregion

    #region Write

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Write(ReadOnlySpan<byte> buffer)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>));
        UnderlyingStream.Write(buffer);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LeaveOpenStream<TUnderlying>));
        return UnderlyingStream.WriteAsync(buffer, cancellationToken);
    }

    #endregion
}