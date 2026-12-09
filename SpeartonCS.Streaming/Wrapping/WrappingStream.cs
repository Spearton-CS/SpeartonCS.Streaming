using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Wrapping;

///// <summary>
///// <see cref="WrappingStream{TUnderlying}"/> that wraps abstract <see cref="Stream"/>
///// </summary>
//public abstract class WrappingStream : WrappingStream<Stream>
//{
//    /// <summary>
//    /// Sets <see cref="WrappingStream{TUnderlying}.UnderlyingStream"/> without checks
//    /// </summary>
//    /// <param name="underlying"></param>
//    protected WrappingStream(Stream underlying) : base(underlying) { }
//}

/// <summary>
/// <see cref="ModernStream"/> that wraps <see cref="UnderlyingStream"/> and passing it's
/// CanRead, CanWrite, CanSeek, CanTimeout;
/// ReadTimeout, WriteTimeout;
/// Length, Position;
/// SetLength(long), Seek(long, SeekOrigin);
/// Close, Dispose(bool), DisposeAsync;
/// Flush, FlushAsync(CancellationToken);
/// Read(Span{byte}), ReadAsync(Memory{byte}, CancellationToken);
/// Write(ReadOnlySpan{byte}), WriteAsync(ReadOnlyMemory{byte}, CancellationToken);
/// </summary>
public abstract class WrappingStream<TUnderlying> : ModernStream
    where TUnderlying : Stream
{
    /// <summary>
    /// Sets <see cref="UnderlyingStream"/> without checks
    /// </summary>
    /// <param name="underlying"></param>
    protected WrappingStream(TUnderlying underlying) => UnderlyingStream = underlying;

    public TUnderlying UnderlyingStream { get; protected set; }

    #region Properties

    /// <inheritdoc/>
    public override bool CanRead
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingStream.CanRead;
    }
    /// <inheritdoc/>
    public override bool CanWrite
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingStream.CanWrite;
    }

    /// <inheritdoc/>
    public override bool CanSeek
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingStream.CanSeek;
    }
    /// <inheritdoc/>
    public override bool CanTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingStream.CanTimeout;
    }

    /// <inheritdoc/>
    public override int ReadTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingStream.ReadTimeout;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set => UnderlyingStream.ReadTimeout = value;
    }
    /// <inheritdoc/>
    public override int WriteTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingStream.WriteTimeout;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set => UnderlyingStream.WriteTimeout = value;
    }

    /// <inheritdoc/>
    public override long Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingStream.Length;
    }
    /// <inheritdoc/>
    public override long Position
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingStream.Position;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set => UnderlyingStream.Position = value;
    }

    #endregion

    #region Manage

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void SetLength(long value) => UnderlyingStream.SetLength(value);
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override long Seek(long offset, SeekOrigin origin) => UnderlyingStream.Seek(offset, origin);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Close() => UnderlyingStream.Close();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            UnderlyingStream.Dispose();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask DisposeAsync() => UnderlyingStream.DisposeAsync();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Flush() => UnderlyingStream.Flush();
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override Task FlushAsync(CancellationToken cancellationToken) => UnderlyingStream.FlushAsync(cancellationToken);

    #endregion

    #region Read

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int Read(Span<byte> buffer) => UnderlyingStream.Read(buffer);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default) => UnderlyingStream.ReadAsync(buffer, ct);

    #endregion

    #region Write

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Write(ReadOnlySpan<byte> buffer) => UnderlyingStream.Write(buffer);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken ct = default) => UnderlyingStream.WriteAsync(buffer, ct);

    #endregion

    #region Meta

    /// <summary>
    /// Const for <see cref="ToString"/>
    /// </summary>
    public const string ToStringConst = $"WrappingStream<{nameof(UnderlyingStream)}>";
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override string ToString() => ToStringConst;

    #endregion
}