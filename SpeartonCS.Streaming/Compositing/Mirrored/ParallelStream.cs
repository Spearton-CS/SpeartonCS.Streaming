using SpeartonCS.Streaming.Extensions;

using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Compositing.Mirrored;

/// <summary>
/// <see cref="CompositingStream{TInput, TOutput}"/> of <see cref="UnderlyingStreams"/> parallel streams. On read returns result of last <typeparamref name="TParallel"/>, but reads only one if !<see cref="ParallelReadAllowed"/>.
/// On write writes to only one if !<see cref="ParallelWriteAllowed"/>.
/// 
/// <see cref="Length"/> returns <see cref="Math.Min(long, long)"/> of <see cref="Stream.Length"/> of <see cref="UnderlyingStreams"/>, otherwise (<see cref="LengthReturnsMax"/>) - <see cref="Math.Max(long, long)"/>.
/// 
/// Non-seekable.
/// </summary>
public class ParallelStream<TParallel> : CompositingStream<TParallel, TParallel>
    where TParallel : Stream
{
    [Flags]
    private enum ParallelStreamFlags : uint
    {
        None = 0,

        ParallelReadAllowed = 1 << 0,
        ParallelWriteAllowed = 1 << 1,

        LengthReturnsMax = 1 << 2,
    }

    public ParallelStream(bool parallelReadAllowed, bool parallelWriteAllowed, params TParallel[] underlyingStreams)
    {
        ArgumentNullException.ThrowIfNull(underlyingStreams, nameof(underlyingStreams));
        if (underlyingStreams.Length == 0)
            throw new ArgumentException("At least one underlying stream must be provided.", nameof(underlyingStreams));
        for (int i = 0; i < underlyingStreams.Length; i++)
        {
            var stream = underlyingStreams[i];

            ArgumentNullException.ThrowIfNull(stream, $"underlyingStreams[{i}]");
            if (parallelReadAllowed && !stream.CanRead)
                throw new ArgumentException($"Underlying stream at index {i} does not support reading.", $"underlyingStreams[{i}]");
            if (parallelWriteAllowed && !stream.CanWrite)
                throw new ArgumentException($"Underlying stream at index {i} does not support writing.", $"underlyingStreams[{i}]");
        }

        UnderlyingStreams = underlyingStreams;
        ParallelReadAllowed = parallelReadAllowed;
        ParallelWriteAllowed = parallelWriteAllowed;
    }

    public TParallel[] UnderlyingStreams { get; protected set; }

    private ParallelStreamFlags flags;
    public bool ParallelReadAllowed
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (flags & ParallelStreamFlags.ParallelReadAllowed) != 0;
        set
        {
            if (value)
                flags |= ParallelStreamFlags.ParallelReadAllowed;
            else
                flags &= ~ParallelStreamFlags.ParallelReadAllowed;
        }
    }
    public bool ParallelWriteAllowed
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (flags & ParallelStreamFlags.ParallelWriteAllowed) != 0;
        set
        {
            if (value)
                flags |= ParallelStreamFlags.ParallelWriteAllowed;
            else
                flags &= ~ParallelStreamFlags.ParallelWriteAllowed;
        }
    }

    public bool LengthReturnsMax
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (flags & ParallelStreamFlags.LengthReturnsMax) != 0;
        set
        {
            if (value)
                flags |= ParallelStreamFlags.LengthReturnsMax;
            else
                flags &= ~ParallelStreamFlags.LengthReturnsMax;
        }
    }

    #region Properties

    /// <inheritdoc/>
    public override bool CanRead
    {
        get
        {
            foreach (var stream in UnderlyingStreams)
                if (stream.CanRead)
                    return true;
            return false;
        }
    }
    /// <inheritdoc/>
    public override bool CanWrite
    {
        get
        {
            foreach (var stream in UnderlyingStreams)
                if (stream.CanWrite)
                    return true;
            return false;
        }
    }
    /// <inheritdoc/>
    public override bool CanSeek
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => false;
    }

    /// <inheritdoc/>
    public override long Length
    {
        get
        {
            long min = long.MaxValue, max = 0;
            foreach (var stream in UnderlyingStreams)
            {
                if (stream.CanSeek)
                {
                    long len = stream.Length;
                    min = Math.Min(min, len);
                    max = Math.Max(max, len);
                }
            }
            return LengthReturnsMax ? max : min;
        }
    }
    /// <inheritdoc/>
    public override void SetLength(long value)
    {
        foreach (var stream in UnderlyingStreams)
            stream.SetLength(value);
    }

    /// <inheritdoc/>
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }
    /// <inheritdoc/>
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    #endregion

    #region CompositingStream

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override IEnumerable<TParallel> AsInputEnumerable() => UnderlyingStreams;
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override IEnumerable<TParallel> AsOutputEnumerable() => UnderlyingStreams;

    #endregion

    #region Manage

    /// <inheritdoc/>
    public override void Flush()
    {
        foreach (var stream in UnderlyingStreams)
            stream.Flush();
    }
    /// <inheritdoc/>
    public override async Task FlushAsync(CancellationToken cancellationToken)
    {
        foreach (var stream in UnderlyingStreams)
            await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override void Close()
    {
        foreach (var stream in UnderlyingStreams)
            stream.Close();
        GC.SuppressFinalize(this);
    }
    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        foreach (var stream in UnderlyingStreams)
            stream.Close();
        GC.SuppressFinalize(this);
    }
    /// <inheritdoc/>
    public override async ValueTask DisposeAsync()
    {
        foreach (var stream in UnderlyingStreams)
            await stream.DisposeAsync().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }

    #endregion

    #region Read

    /// <inheritdoc/>
    public override int Read(Span<byte> buffer)
    {
        bool parallelRead = ParallelReadAllowed;

        int read = 0;
        foreach (var stream in UnderlyingStreams)
            if (stream.CanRead)
            {
                read = Math.Max(read, stream.Read(buffer));
                if (!parallelRead)
                    break;
            }

        return read;
    }

    /// <inheritdoc/>
    public override long Read(Stream output, long count, int temporalBufferSize = 8192, bool autoFlush = true)
    {
        if (output.CanSeek)
        {
            ValidateReadAbstractArguments(this, output, count, temporalBufferSize, autoFlush);

            bool parallelReadAllowed = ParallelReadAllowed;
            long outputStart = output.Position;

            long read = 0;
            foreach (var stream in UnderlyingStreams)
                if (stream.CanRead)
                {
                    read = Math.Max(read, stream.Read(output, count, temporalBufferSize, autoFlush));

                    if (!parallelReadAllowed) break;
                    else output.Position = outputStart;
                }
            output.Position = outputStart + read;

            return read;
        }
        else
            return base.Read(output, count, temporalBufferSize, autoFlush);
    }

    /// <inheritdoc/>
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        bool parallelRead = ParallelReadAllowed;

        int read = 0;
        foreach (var stream in UnderlyingStreams)
            if (stream.CanRead)
            {
                read = Math.Max(read, await stream.ReadAsync(buffer, ct).ConfigureAwait(false));
                if (!parallelRead)
                    break;
            }

        return read;
    }

    /// <inheritdoc/>
    public override async ValueTask<long> ReadAsync(Stream output, long count, int temporalBufferSize = 8192, bool autoFlush = true, CancellationToken ct = default)
    {
        if (output.CanSeek)
        {
            ValidateReadAbstractArguments(this, output, count, temporalBufferSize, autoFlush);
            ct.ThrowIfCancellationRequested();

            bool parallelReadAllowed = ParallelReadAllowed;
            long outputStart = output.Position;

            long read = 0;
            foreach (var stream in UnderlyingStreams)
                if (stream.CanRead)
                {
                    read = Math.Max(read, await stream.ReadAsync(output, count, temporalBufferSize, autoFlush, ct).ConfigureAwait(false));

                    if (!parallelReadAllowed) break;
                    else output.Position = outputStart;
                }
            output.Position = outputStart + read;

            return read;
        }
        else
            return await base.ReadAsync(output, count, temporalBufferSize, autoFlush, ct).ConfigureAwait(false);
    }

    #endregion

    #region Write
    
    /// <inheritdoc/>
    public override void Write(ReadOnlySpan<byte> buffer)
    {
        bool parallelWrite = ParallelWriteAllowed;
        foreach (var stream in UnderlyingStreams)
            if (stream.CanWrite)
            {
                stream.Write(buffer);
                if (!parallelWrite)
                    return;
            }
    }

    /// <inheritdoc/>
    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        bool parallelWrite = ParallelWriteAllowed;
        foreach (var stream in UnderlyingStreams)
            if (stream.CanWrite)
            {
                await stream.WriteAsync(buffer, ct).ConfigureAwait(false);
                if (!parallelWrite)
                    return;
            }
    }

    #endregion
}