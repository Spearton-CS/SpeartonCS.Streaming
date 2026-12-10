using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SpeartonCS.Streaming;

/// <summary>
/// <see cref="Stream"/> in modern, simple form. Used for every <see cref="Stream"/> in this library.
/// </summary>
public abstract class ModernStream : Stream
{
    #region Validate..Arguments

    /// <summary>Validates arguments provided to reading and writing methods on <see cref="Stream"/>.</summary>
    /// <param name="buffer">The array "buffer" argument passed to the reading or writing method.</param>
    /// <param name="offset">The integer "offset" argument passed to the reading or writing method.</param>
    /// <param name="count">The integer "count" argument passed to the reading or writing method.</param>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> was null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> was outside the bounds of <paramref name="buffer"/>, or
    /// <paramref name="count"/> was negative, or the range specified by the combination of
    /// <paramref name="offset"/> and <paramref name="count"/> exceed the length of <paramref name="buffer"/>.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static new void ValidateBufferArguments(byte[] buffer, int offset, int count) => Stream.ValidateBufferArguments(buffer, offset, count);
    /// <summary>Validates arguments provided to the <see cref="Stream.CopyTo(Stream, int)"/> or <see cref="Stream.CopyToAsync(Stream, int, CancellationToken)"/> methods.</summary>
    /// <param name="destination">The <see cref="Stream"/> "destination" argument passed to the copy method.</param>
    /// <param name="bufferSize">The integer "bufferSize" argument passed to the copy method.</param>
    /// <exception cref="ArgumentNullException"><paramref name="destination"/> was null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="bufferSize"/> was not a positive value.</exception>
    /// <exception cref="NotSupportedException"><paramref name="destination"/> does not support writing.</exception>
    /// <exception cref="ObjectDisposedException"><paramref name="destination"/> does not support writing or reading.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static new void ValidateCopyToArguments(Stream destination, int bufferSize) => Stream.ValidateCopyToArguments(destination, bufferSize);
    /// <summary>
    /// Validates arguments provided to ReadAtLeast, ReadExactly methods on <see cref="Stream"/>
    /// </summary>
    /// <param name="bufferLength"></param>
    /// <param name="minimumBytes"></param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static new void ValidateReadAtLeastArguments(int bufferLength, int minimumBytes)
    {
#if NET8_0_OR_GREATER
        ArgumentOutOfRangeException.ThrowIfNegative(minimumBytes, nameof(minimumBytes));
        ArgumentOutOfRangeException.ThrowIfLessThan(bufferLength, minimumBytes, nameof(bufferLength));
#else
    if (minimumBytes < 0)
        throw new ArgumentOutOfRangeException(nameof(minimumBytes), "minimumBytes must be non-negative");
    if (bufferLength < minimumBytes)
        throw new ArgumentOutOfRangeException(nameof(bufferLength), "bufferLength must be equal or greater than minimumBytes");
#endif
    }

    #endregion

    #region Begin|End read|write

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state)
    {
        ValidateBufferArguments(buffer, offset, count);
#if NET8_0_OR_GREATER
        return TaskToAsyncResult.Begin(ReadAsync(buffer.AsMemory(offset, count)).AsTask(), callback, state);
#else
        return Compatibility.Net67.TaskToAsyncResult.Begin(ReadAsync(buffer.AsMemory(offset, count)).AsTask(), callback, state);
#endif
    }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int EndRead(IAsyncResult asyncResult)
        =>
#if NET8_0_OR_GREATER
        TaskToAsyncResult.End<int>(asyncResult);
#else
        Compatibility.Net67.TaskToAsyncResult.End<int>(asyncResult);
#endif

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state)
    {
        ValidateBufferArguments(buffer, offset, count);
#if NET8_0_OR_GREATER
        return TaskToAsyncResult.Begin(WriteAsync(buffer.AsMemory(offset, count)).AsTask(), callback, state);
#else
        return Compatibility.Net67.TaskToAsyncResult.Begin(WriteAsync(buffer.AsMemory(offset, count)).AsTask(), callback, state);
#endif
    }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void EndWrite(IAsyncResult asyncResult)
        =>
#if NET8_0_OR_GREATER
        TaskToAsyncResult.End(asyncResult);
#else
        Compatibility.Net67.TaskToAsyncResult.End(asyncResult);
#endif

    #endregion

    #region Copy

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void CopyTo(Stream destination, int bufferSize = 8192)
        => Read(destination, long.MaxValue, bufferSize);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override Task CopyToAsync(Stream destination, int bufferSize = 8192, CancellationToken cancellationToken = default)
        => ReadAsync(destination, long.MaxValue, bufferSize, ct: cancellationToken).AsTask();

    #endregion

    #region Read|write

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int Read(byte[] buffer, int offset, int count)
    {
        ValidateBufferArguments(buffer, offset, count);
        return Read(buffer.AsSpan(offset, count));
    }
    /// <inheritdoc/>
    public override abstract int Read(Span<byte> buffer);

    /// <summary>
    /// Reads this <see cref="ModernStream"/> into <paramref name="output"/>.
    /// As default uses <see cref="Read(Span{byte})"/> cycle.
    /// </summary>
    /// <param name="output"></param>
    /// <param name="count">Can be greater than <see cref="Stream.Length"/> of this <see cref="ModernStream"/>, but as default Read methods - will return real read bytes</param>
    /// <param name="temporalBufferSize">Size of buffer if this method will pool some</param>
    /// <param name="autoFlush"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    public virtual long Read(
        Stream output, long count,
        int temporalBufferSize = 8192, bool autoFlush = true)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Must be positive (> 0)");
        else if (temporalBufferSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(temporalBufferSize), "Must be positive (> 0)");
        else if (!CanRead)
            throw new InvalidOperationException("Input Stream can't read");
        else if (!output.CanWrite)
            throw new InvalidOperationException("Output Stream can't write");
        else
        {
            byte[] temporalBuffer = ArrayPool<byte>.Shared.Rent(temporalBufferSize);
            var slice = temporalBuffer.AsSpan(0, temporalBufferSize);
            try
            {
                long read = 0;
                while (count > 0)
                {
                    if (count < slice.Length)
                        slice = slice[..(int)count];
                    int readStep = Read(slice);
                    read += readStep; count -= readStep;
                    output.Write(slice[..readStep]); if (autoFlush) output.Flush();
                    if (readStep == 0)
                        break;
                }

                return read;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(temporalBuffer);
            }
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Write(byte[] buffer, int offset, int count)
    {
        ValidateBufferArguments(buffer, offset, count);
        Write(buffer.AsSpan(offset, count));
    }
    /// <inheritdoc/>
    public abstract override void Write(ReadOnlySpan<byte> buffer);

    /// <summary>
    /// Writes <paramref name="input"/> into this <see cref="ModernStream"/>.
    /// As default uses <see cref="StreamExtensions.Write(Stream, Stream, long, int, bool)"/> where TOutput - this <see cref="ModernStream"/>
    /// </summary>
    /// <param name="input"></param>
    /// <param name="count">Can be greater than <see cref="Stream.Length"/> of <paramref name="input"/>, but as default Read methods - will return real written bytes</param>
    /// <param name="temporalBufferSize">Size of buffer if this method will pool some</param>
    /// <param name="autoFlush"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public virtual long Write(
        Stream input, long count,
        int temporalBufferSize = 8192, bool autoFlush = true)

        => input.Read(this, count, temporalBufferSize, autoFlush);

    #endregion

    #region Read|Write byte

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int ReadByte()
    {
        Span<byte> stack = stackalloc byte[1];
        return Read(stack) == 0 ? -1 : stack[0];
    }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void WriteByte(byte value) => Write(MemoryMarshal.CreateReadOnlySpan(ref value, 1));

    #endregion

    #region Read|write async

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken ct = default)
    {
        ValidateBufferArguments(buffer, offset, count);
        return ReadAsync(buffer.AsMemory(offset, count), ct).AsTask();
    }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default)
        => ct.IsCancellationRequested ? ValueTask.FromCanceled<int>(ct) : ValueTask.FromResult(Read(buffer.Span));

    /// <summary>
    /// Reads this <see cref="ModernStream"/> into <paramref name="output"/>.
    /// As default uses <see cref="ReadAsync(Memory{byte}, CancellationToken)"/> cycle.
    /// </summary>
    /// <param name="output"></param>
    /// <param name="count">Can be greater than <see cref="Stream.Length"/> of this <see cref="ModernStream"/>, but as default Read methods - will return real read bytes</param>
    /// <param name="temporalBufferSize">Size of buffer if this method will pool some</param>
    /// <param name="autoFlush"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    public virtual async ValueTask<long> ReadAsync(
        Stream output, long count,
        int temporalBufferSize = 8192, bool autoFlush = true, CancellationToken ct = default)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Must be positive (> 0)");
        else if (temporalBufferSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(temporalBufferSize), "Must be positive (> 0)");
        else if (!CanRead)
            throw new InvalidOperationException("Input Stream can't read");
        else if (!output.CanWrite)
            throw new InvalidOperationException("Output Stream can't write");
        else
        {
            ct.ThrowIfCancellationRequested();
            byte[] temporalBuffer = ArrayPool<byte>.Shared.Rent(temporalBufferSize);
            var slice = temporalBuffer.AsMemory(0, temporalBufferSize);
            try
            {
                long read = 0;
                while (count > 0)
                {
                    if (count < slice.Length)
                        slice = slice[..(int)count];
                    int readStep = await ReadAsync(slice, ct).ConfigureAwait(false);
                    read += readStep; count -= readStep;
                    await output.WriteAsync(slice[..readStep], ct).ConfigureAwait(false); if (autoFlush) await output.FlushAsync(ct).ConfigureAwait(false);
                    if (readStep == 0)
                        break;
                }

                return read;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(temporalBuffer);
            }
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken ct = default)
    {
        ValidateBufferArguments(buffer, offset, count);
        return WriteAsync(buffer.AsMemory(offset, count), ct).AsTask();
    }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken ct = default)
    {
        if (ct.IsCancellationRequested)
            return ValueTask.FromCanceled(ct);
        Write(buffer.Span);
        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// Writes <paramref name="input"/> into this <see cref="ModernStream"/>.
    /// As default uses <see cref="StreamExtensions.WriteAsync(Stream, Stream, long, int, bool, CancellationToken)"/> where TOutput - this <see cref="ModernStream"/>
    /// </summary>
    /// <typeparam name="TInput"></typeparam>
    /// <param name="input"></param>
    /// <param name="count">Can be greater than <see cref="Stream.Length"/> of <paramref name="input"/>, but as default Read methods - will return real written bytes</param>
    /// <param name="temporalBufferSize">Size of buffer if this method will pool some</param>
    /// <param name="autoFlush"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public virtual ValueTask<long> WriteAsync(
        Stream input, long count,
        int temporalBufferSize = 8192, bool autoFlush = true, CancellationToken ct = default)

        => input.ReadAsync(this, count, temporalBufferSize, autoFlush, ct);

    #endregion
}