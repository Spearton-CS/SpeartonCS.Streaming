using System.Buffers;

namespace SpeartonCS.Streaming;

/// <summary>
/// <see cref="Stream"/>, but instead of <see cref="byte"/> handles <typeparamref name="T"/>
/// </summary>
/// <typeparam name="T"></typeparam>
[Obsolete("To be implemented")]
public abstract class Stream<T> : IDisposable, IAsyncDisposable
{
    #region Validate args

    public static void ValidateReadAbstractArguments(Stream<T> input, Stream<T> output, long count, int temporalBufferSize, bool autoFlush)
    {
        if (!input.CanRead)
            throw new ArgumentException("Input can't read", nameof(input));
        if (!output.CanWrite)
            throw new ArgumentException("Output can't write", nameof(output));
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be non-negative");
        if (temporalBufferSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(temporalBufferSize), "Temporal buffer size must be positive");
    }

    #endregion

    #region Properties

    public abstract bool CanRead { get; }
    public abstract bool CanWrite { get; }
    public abstract bool CanSeek { get; }
    public abstract bool Lengthable { get; }

    public abstract long Position { get; set; }
    public abstract long Length { get; set; }

    public abstract long Seek(long offset, SeekOrigin origin);

    #endregion

    #region Manage

    public abstract void Flush();
    public abstract ValueTask FlushAsync();

    //public abstract bool Disposed { get; }
    public abstract void Dispose();
    public abstract ValueTask DisposeAsync();

    #endregion

    #region Read sync

    public abstract int Read(Span<T> buffer);
    public virtual int ReadAtLeast(Span<T> buffer, int minimum, bool throwOnEndOfStream = true)
    {
        ModernStream.ValidateReadAtLeastArguments(buffer.Length, minimum);
        return ReadAtLeastCore(buffer, minimum, throwOnEndOfStream);
    }
    public virtual int ReadExactly(Span<T> buffer) => ReadAtLeastCore(buffer, buffer.Length, true);

    protected virtual int ReadAtLeastCore(Span<T> buffer, int minimum, bool throwOnEndOfStream)
    {
        int totalRead = 0;
        while (totalRead < minimum)
        {
            int read = Read(buffer[totalRead..]);
            if (read == 0)
            {
                if (throwOnEndOfStream)
                    throw new EndOfStreamException();
                return totalRead;
            }
            totalRead += read;
        }
        return totalRead;
    }

    public virtual long Read(Stream<T> output, long count, int temporalBufferSize = 256, bool autoFlush = true)
    {
        ValidateReadAbstractArguments(this, output, count, temporalBufferSize, autoFlush);
        return ReadAbstractCore(this, output, count, temporalBufferSize, autoFlush);
    }
    //ReadAtLeast
    //ReadExactly

    protected virtual long ReadAbstractCore(Stream<T> input, Stream<T> output, long count, int temporalBufferSize, bool autoFlush)
    {
        T[] temporalBuffer = ArrayPool<T>.Shared.Rent(temporalBufferSize);
        var slice = temporalBuffer.AsSpan(0, temporalBufferSize);
        try
        {
            long read = 0;
            while (count > 0)
            {
                if (count < slice.Length)
                    slice = slice[..(int)count];
                int readStep = input.Read(slice);
                read += readStep; count -= readStep;
                output.Write(slice[..readStep]); if (autoFlush) output.Flush();
                if (readStep == 0)
                    break;
            }

            return read;
        }
        finally
        {
            ArrayPool<T>.Shared.Return(temporalBuffer);
        }
    }

    #endregion

    #region Write sync

    public abstract int Write(ReadOnlySpan<T> buffer);

    public virtual int WriteAtLeast(ReadOnlySpan<T> buffer, int minimum, bool throwOnEndOfStream = true)
    {
        ModernStream.ValidateReadAtLeastArguments(buffer.Length, minimum);
        return WriteAtLeastCore(buffer, minimum, throwOnEndOfStream);
    }
    public virtual int WriteExactly(ReadOnlySpan<T> buffer) => WriteAtLeastCore(buffer, buffer.Length, true);

    protected virtual int WriteAtLeastCore(ReadOnlySpan<T> buffer, int minimum, bool throwOnEndOfStream)
    {
        int totalWritten = 0;
        while (totalWritten < minimum)
        {
            int written = Write(buffer[totalWritten..]);
            if (written == 0)
            {
                if (throwOnEndOfStream)
                    throw new EndOfStreamException();
                return totalWritten;
            }
            totalWritten += written;
        }
        return totalWritten;
    }

    public virtual long Write(Stream<T> input, long count, int temporalBufferSize = 256, bool autoFlush = true)
    {
        ValidateReadAbstractArguments(input, this, count, temporalBufferSize, autoFlush);
        return ReadAbstractCore(input, this, count, temporalBufferSize, autoFlush);
    }
    //WriteAtLeast
    //WriteExactly

    #endregion

    #region Read async

    public virtual ValueTask<int> ReadAsync(Memory<T> buffer, CancellationToken ct = default)
        => ct.IsCancellationRequested
            ? ValueTask.FromCanceled<int>(ct)
            : ValueTask.FromResult(Read(buffer.Span));
    
    public virtual ValueTask<int> ReadAtLeastAsync(Memory<T> buffer, int minimum, bool throwOnEndOfStream = true, CancellationToken ct = default)
    {
        ModernStream.ValidateReadAtLeastArguments(buffer.Length, minimum);
        return ReadAtLeastAsyncCore(buffer, minimum, throwOnEndOfStream, ct);
    }
    public virtual ValueTask<int> ReadExactlyAsync(Memory<T> buffer, CancellationToken ct = default) => ReadAtLeastAsyncCore(buffer, buffer.Length, true, ct);

    protected virtual async ValueTask<int> ReadAtLeastAsyncCore(Memory<T> buffer, int minimum, bool throwOnEndOfStream, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        int totalRead = 0;
        while (totalRead < minimum)
        {
            int read = await ReadAsync(buffer[totalRead..], ct).ConfigureAwait(false);
            if (read == 0)
            {
                if (throwOnEndOfStream)
                    throw new EndOfStreamException();
                return totalRead;
            }
            totalRead += read;
        }
        return totalRead;
    }

    public virtual ValueTask<long> ReadAsync(Stream<T> output, long count, int temporalBufferSize = 256, bool autoFlush = true, CancellationToken ct = default)
    {
        ValidateReadAbstractArguments(this, output, count, temporalBufferSize, autoFlush);
        return ReadAbstractAsyncCore(this, output, count, temporalBufferSize, autoFlush, ct);
    }
    //ReadAtLeastAsync
    //ReadExactlyAsync

    protected virtual async ValueTask<long> ReadAbstractAsyncCore(Stream<T> input, Stream<T> output, long count, int temporalBufferSize, bool autoFlush, CancellationToken ct)
    {
        T[] temporalBuffer = ArrayPool<T>.Shared.Rent(temporalBufferSize);
        var slice = temporalBuffer.AsMemory(0, temporalBufferSize);
        try
        {
            long read = 0;
            while (count > 0)
            {
                if (count < slice.Length)
                    slice = slice[..(int)count];
                int readStep = await input.ReadAsync(slice, ct).ConfigureAwait(false);
                read += readStep; count -= readStep;
                await output.WriteAsync(slice[..readStep]).ConfigureAwait(false); if (autoFlush) await output.FlushAsync();
                if (readStep == 0)
                    break;
            }

            return read;
        }
        finally
        {
            ArrayPool<T>.Shared.Return(temporalBuffer);
        }
    }

    #endregion

    #region Write async

    public virtual ValueTask<int> WriteAsync(ReadOnlyMemory<T> buffer, CancellationToken ct = default)
        => ct.IsCancellationRequested
            ? ValueTask.FromCanceled<int>(ct)
            : ValueTask.FromResult(Write(buffer.Span));

    public virtual ValueTask<int> WriteAtLeastAsync(ReadOnlyMemory<T> buffer, int minimum, bool throwOnEndOfStream = true, CancellationToken ct = default)
    {
        ModernStream.ValidateReadAtLeastArguments(buffer.Length, minimum);
        return WriteAtLeastAsyncCore(buffer, minimum, throwOnEndOfStream, ct);
    }
    public virtual ValueTask<int> WriteExactlyAsync(ReadOnlyMemory<T> buffer, CancellationToken ct = default) => WriteAtLeastAsyncCore(buffer, buffer.Length, true, ct);

    protected virtual async ValueTask<int> WriteAtLeastAsyncCore(ReadOnlyMemory<T> buffer, int minimum, bool throwOnEndOfStream, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        int totalWritten = 0;
        while (totalWritten < minimum)
        {
            int written = await WriteAsync(buffer[totalWritten..], ct).ConfigureAwait(false);
            if (written == 0)
            {
                if (throwOnEndOfStream)
                    throw new EndOfStreamException();
                return totalWritten;
            }
            totalWritten += written;
        }
        return totalWritten;
    }

    public virtual ValueTask<long> WriteAsync(Stream<T> input, long count, int temporalBufferSize = 256, bool autoFlush = true, CancellationToken ct = default)
    {
        ValidateReadAbstractArguments(input, this, count, temporalBufferSize, autoFlush);
        return ReadAbstractAsyncCore(input, this, count, temporalBufferSize, autoFlush, ct);
    }
    //WriteAtLeastAsync
    //WriteExactlyAsync

    #endregion
}