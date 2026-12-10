using System.Buffers;
using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming;

public static class StreamExtensions
{
    public static long Read(
        this Stream input, Stream output, long count,
        int temporalBufferSize = 8192, bool autoFlush = true)
    {
        if (input is ModernStream modernSource)
            return modernSource.Read(output, count, temporalBufferSize, autoFlush);
        else if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Must be positive (> 0)");
        else if (temporalBufferSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(temporalBufferSize), "Must be positive (> 0)");
        else if (!input.CanRead)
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
                ArrayPool<byte>.Shared.Return(temporalBuffer);
            }
        }
    }

    public static async ValueTask<long> ReadAsync(
        this Stream input, Stream output, long count,
        int temporalBufferSize = 8192, bool autoFlush = true, CancellationToken ct = default)
    {
        if (input is ModernStream modernSource)
            return await modernSource.ReadAsync(output, count, temporalBufferSize, autoFlush, ct);
        else if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Must be positive (> 0)");
        else if (temporalBufferSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(temporalBufferSize), "Must be positive (> 0)");
        else if (!input.CanRead)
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
                    int readStep = await input.ReadAsync(slice, ct).ConfigureAwait(false);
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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long Write(
        this Stream output, Stream input, long count,
        int temporalBufferSize = 8192, bool autoFlush = true)

        => Read(input, output, count, temporalBufferSize, autoFlush);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ValueTask<long> WriteAsync(
        this Stream output, Stream input, long count,
        int temporalBufferSize = 8192, bool autoFlush = true, CancellationToken ct = default)

        => ReadAsync(input, output, count, temporalBufferSize, autoFlush, ct);
}