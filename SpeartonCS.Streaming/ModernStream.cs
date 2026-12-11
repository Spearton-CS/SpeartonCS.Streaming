using SpeartonCS.Streaming.Extensions;

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SpeartonCS.Streaming;

/// <summary>
/// <see cref="Stream"/> in modern, simple form. Used for every <see cref="Stream"/> in this library.
/// </summary>
public abstract class ModernStream : Stream
{
    #region Validate..Arguments

    /// <summary>
    /// Just shortcut to <see cref="Stream.ValidateBufferArguments(byte[], int, int)"/>
    /// </summary>
    /// <param name="buffer"></param>
    /// <param name="offset"></param>
    /// <param name="count"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static new void ValidateBufferArguments(byte[] buffer, int offset, int count) => Stream.ValidateBufferArguments(buffer, offset, count);
    
    /// <summary>
    /// Just shortcut to <see cref="Stream.ValidateCopyToArguments(Stream, int)"/>
    /// </summary>
    /// <param name="destination"></param>
    /// <param name="bufferSize"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static new void ValidateCopyToArguments(Stream destination, int bufferSize) => Stream.ValidateCopyToArguments(destination, bufferSize);
    
    /// <summary>
    /// Validates arguments provided to ReadAtLeast, ReadExactly methods on <see cref="Stream"/>
    /// </summary>
    /// <param name="bufferLength"></param>
    /// <param name="minimumBytes"></param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static void ValidateReadAtLeastArguments(int bufferLength, int minimumBytes)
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

    /// <summary>
    /// Just shortcut to <see cref="StreamExtensions.ValidateReadAbstractArguments(Stream, Stream, long, int, bool)"/>
    /// </summary>
    /// <param name="input"></param>
    /// <param name="output"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ValidateReadAbstractArguments(Stream input, Stream output, long count, int temporalBufferSize, bool autoFlush)
        => StreamExtensions.ValidateReadAbstractArguments(input, output, count, temporalBufferSize, autoFlush);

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

    #region Read|write Stream

    /// <summary>
    /// As default is <see cref="StreamExtensions.ValidateReadAbstractArguments(Stream, Stream, long, int, bool)"/> + <see cref="StreamExtensions.ReadAbstract(Stream, Stream, long, int, bool)"/>.
    /// 
    /// Should NEVER to call <see cref="Write(Stream, long, int, bool)"/> or <see cref="WriteAsync(Stream, long, int, bool, CancellationToken)"/>
    /// </summary>
    /// <param name="output"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <returns>Count of read bytes</returns>
    public virtual long Read(Stream output, long count, int temporalBufferSize = 8192, bool autoFlush = true)
    {
        ValidateReadAbstractArguments(this, output, count, temporalBufferSize, autoFlush);
        if (count == 0)
            return 0;
        else
            return StreamExtensions.ReadAbstract(this, output, count, temporalBufferSize, autoFlush);
    }

    /// <summary>
    /// As default if <paramref name="input"/> is <see cref="ModernStream"/> then <see cref="Read(Stream, long, int, bool)"/>,
    /// else <see cref="StreamExtensions.ValidateReadAbstractArguments(Stream, Stream, long, int, bool)"/> + <see cref="StreamExtensions.ReadAbstract(Stream, Stream, long, int, bool)"/>
    /// </summary>
    /// <param name="input"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public virtual long Write(Stream input, long count, int temporalBufferSize = 8192, bool autoFlush = true)
    {
        if (input is ModernStream modernInput)
            return modernInput.Read(this, count, temporalBufferSize, autoFlush);
        else
        {
            ValidateReadAbstractArguments(input, this, count, temporalBufferSize, autoFlush);
            if (count == 0)
                return 0;
            else
                return StreamExtensions.ReadAbstract(input, this, count, temporalBufferSize, autoFlush);
        }
    }

    /// <summary>
    /// As default is <see cref="ValidateReadAbstractArguments(Stream, Stream, long, int, bool)"/> + <see cref="StreamExtensions.ReadAbstractAsync(Stream, Stream, long, int, bool, CancellationToken)"/>
    /// 
    /// Should NEVER to call <see cref="Write(Stream, long, int, bool)"/> or <see cref="WriteAsync(Stream, long, int, bool, CancellationToken)"/>
    /// </summary>
    /// <param name="output"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public virtual ValueTask<long> ReadAsync(Stream output, long count, int temporalBufferSize = 8192, bool autoFlush = true, CancellationToken ct = default)
    {
        ValidateReadAbstractArguments(this, output, count, temporalBufferSize, autoFlush);
        if (ct.IsCancellationRequested)
            return ValueTask.FromCanceled<long>(ct);
        else if (count == 0)
            return ValueTask.FromResult(0L);
        else
            return StreamExtensions.ReadAbstractAsync(this, output, count, temporalBufferSize, autoFlush, ct);
    }

    /// <summary>
    /// As default if <paramref name="input"/> is <see cref="ModernStream"/> then <see cref="ReadAsync(Stream, long, int, bool, CancellationToken)"/>,
    /// else <see cref="ValidateReadAbstractArguments(Stream, Stream, long, int, bool)"/> + <see cref="StreamExtensions.ReadAbstractAsync(Stream, Stream, long, int, bool, CancellationToken)"/>
    /// </summary>
    /// <param name="input"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public virtual ValueTask<long> WriteAsync(Stream input, long count, int temporalBufferSize = 8192, bool autoFlush = true, CancellationToken ct = default)
    {
        if (input is ModernStream modernInput)
            return modernInput.ReadAsync(this, count, temporalBufferSize, autoFlush, ct);
        else
        {
            ValidateReadAbstractArguments(input, this, count, temporalBufferSize, autoFlush);
            if (ct.IsCancellationRequested)
                return ValueTask.FromCanceled<long>(ct);
            else if (count == 0)
                return ValueTask.FromResult(0L);
            else
                return StreamExtensions.ReadAbstractAsync(input, this, count, temporalBufferSize, autoFlush, ct);
        }
    }

    #endregion
}