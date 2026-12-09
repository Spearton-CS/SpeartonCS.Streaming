namespace SpeartonCS.Streaming;

/// <summary>
/// <see langword="interface"/> for generic-constainting or <see langword="is"/>-patterning on <see cref="Stream"/>s
/// </summary>
public interface ILengthableStream
{
    /// <summary>
    /// Always when not <see cref="Stream.Close"/>d returns value
    /// </summary>
    public long Length { get; }
}

/// <summary>
/// <see langword="interface"/> for generic-constainting or <see langword="is"/>-patterning on <see cref="Stream"/>s
/// </summary>
public interface ISeekableStream
{
    /// <summary>
    /// Always returns true when not <see cref="Stream.Close"/>d
    /// </summary>
    public bool CanSeek { get; }

    /// <summary>
    /// Always returns non-negative value when not <see cref="Stream.Close"/>d
    /// </summary>
    /// <param name="offset"></param>
    /// <param name="origin"></param>
    /// <returns></returns>
    public long Seek(long offset, SeekOrigin origin);
}

/// <summary>
/// <see langword="interface"/> for generic-constainting or <see langword="is"/>-patterning on <see cref="Stream"/>s
/// </summary>
public interface IReadableStream
{
    /// <summary>
    /// Always returns true when not <see cref="Stream.Close"/>d
    /// </summary>
    public bool CanRead { get; }

    public bool CanTimeout { get; }
    public int ReadTimeout { get; set; }

    public void CopyTo(Stream destination, int bufferSize);
    public Task CopyToAsync(Stream destination, int bufferSize, CancellationToken ct);

    public int ReadByte();
    public int Read(byte[] buffer, int offset, int count);
    public int Read(Span<byte> buffer);

    public IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state);
    public int EndRead(IAsyncResult asyncResult);
    public Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken ct);
    public ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default);

#if NET7_0_OR_GREATER
    public void ReadExactly(Span<byte> buffer);
    public void ReadExactly(byte[] buffer, int offset, int count);
    public int ReadAtLeast(Span<byte> buffer, int minimumBytes, bool throwOnEndOfStream = true);

    public ValueTask ReadExactlyAsync(Memory<byte> buffer, CancellationToken ct = default);
    public ValueTask ReadExactlyAsync(byte[] buffer, int offset, int count, CancellationToken ct = default);
    public ValueTask<int> ReadAtLeastAsync(Memory<byte> buffer, int minimumBytes, bool throwOnEndOfStream = true, CancellationToken ct = default);
#endif
}

/// <summary>
/// <see langword="interface"/> for generic-constainting or <see langword="is"/>-patterning on <see cref="Stream"/>s
/// </summary>
/// <typeparam name="TSelf"></typeparam>
/// <typeparam name="TUnderlying"></typeparam>
public interface IWrappingStream<TSelf, TUnderlying>
    where TSelf : Wrapping.WrappingStream<TUnderlying>, IWrappingStream<TSelf, TUnderlying>
    where TUnderlying : Stream
{
    public TUnderlying UnderlyingStream { get; }

#if NET7_0_OR_GREATER
    ///// <summary>
    ///// Indicates when <see cref="Wrap(Stream)"/> is implemented and able to use.
    ///// </summary>
    //public abstract static bool WrapImplemented { get; }
    /// <summary>
    /// Simplest way to wrap. Means default or none parameters.
    /// </summary>
    public abstract static TSelf Wrap(TUnderlying underlying);
#endif
}