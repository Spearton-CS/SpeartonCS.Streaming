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

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Write(byte[] buffer, int offset, int count)
    {
        ValidateBufferArguments(buffer, offset, count);
        Write(buffer.AsSpan(offset, count));
    }
    /// <inheritdoc/>
    public abstract override void Write(ReadOnlySpan<byte> buffer);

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

    #endregion
}