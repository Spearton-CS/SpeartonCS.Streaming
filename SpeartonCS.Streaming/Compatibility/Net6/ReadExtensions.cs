#if NET6_0
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Compatibility.Net6;

/// <summary>
/// SOURCE FROM .NET BCL, NOTHING WAS CHANGED
/// </summary>
public static class ReadExtensions
{
    /// <summary>
    /// Reads bytes from the current stream and advances the position within the stream until the <paramref name="buffer"/> is filled.
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="buffer">A region of memory. When this method returns, the contents of this region are replaced by the bytes read from the current stream.</param>
    /// <exception cref="EndOfStreamException">
    /// The end of the stream is reached before filling the <paramref name="buffer"/>.
    /// </exception>
    /// <remarks>
    /// When <paramref name="buffer"/> is empty, this read operation will be completed without waiting for available data in the stream.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ReadExactly(this Stream stream, Span<byte> buffer) =>
        _ = stream.ReadAtLeastCore(buffer, buffer.Length, throwOnEndOfStream: true);

    /// <summary>
    /// Reads <paramref name="count"/> number of bytes from the current stream and advances the position within the stream.
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="buffer">
    /// An array of bytes. When this method returns, the buffer contains the specified byte array with the values
    /// between <paramref name="offset"/> and (<paramref name="offset"/> + <paramref name="count"/> - 1) replaced
    /// by the bytes read from the current stream.
    /// </param>
    /// <param name="offset">The byte offset in <paramref name="buffer"/> at which to begin storing the data read from the current stream.</param>
    /// <param name="count">The number of bytes to be read from the current stream.</param>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is outside the bounds of <paramref name="buffer"/>.
    /// -or-
    /// <paramref name="count"/> is negative.
    /// -or-
    /// The range specified by the combination of <paramref name="offset"/> and <paramref name="count"/> exceeds the
    /// length of <paramref name="buffer"/>.
    /// </exception>
    /// <exception cref="EndOfStreamException">
    /// The end of the stream is reached before reading <paramref name="count"/> number of bytes.
    /// </exception>
    /// <remarks>
    /// When <paramref name="count"/> is 0 (zero), this read operation will be completed without waiting for available data in the stream.
    /// </remarks>
    public static void ReadExactly(this Stream stream, byte[] buffer, int offset, int count)
    {
        ModernStream.ValidateBufferArguments(buffer, offset, count);

        _ = stream.ReadAtLeastCore(buffer.AsSpan(offset, count), count, throwOnEndOfStream: true);
    }

    /// <summary>
    /// Reads at least a minimum number of bytes from the current stream and advances the position within the stream by the number of bytes read.
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="buffer">A region of memory. When this method returns, the contents of this region are replaced by the bytes read from the current stream.</param>
    /// <param name="minimumBytes">The minimum number of bytes to read into the buffer.</param>
    /// <param name="throwOnEndOfStream">
    /// <see langword="true"/> to throw an exception if the end of the stream is reached before reading <paramref name="minimumBytes"/> of bytes;
    /// <see langword="false"/> to return less than <paramref name="minimumBytes"/> when the end of the stream is reached.
    /// The default is <see langword="true"/>.
    /// </param>
    /// <returns>
    /// The total number of bytes read into the buffer. This is guaranteed to be greater than or equal to <paramref name="minimumBytes"/>
    /// when <paramref name="throwOnEndOfStream"/> is <see langword="true"/>. This will be less than <paramref name="minimumBytes"/> when the
    /// end of the stream is reached and <paramref name="throwOnEndOfStream"/> is <see langword="false"/>. This can be less than the number
    /// of bytes allocated in the buffer if that many bytes are not currently available.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="minimumBytes"/> is negative, or is greater than the length of <paramref name="buffer"/>.
    /// </exception>
    /// <exception cref="EndOfStreamException">
    /// <paramref name="throwOnEndOfStream"/> is <see langword="true"/> and the end of the stream is reached before reading
    /// <paramref name="minimumBytes"/> bytes of data.
    /// </exception>
    /// <remarks>
    /// When <paramref name="minimumBytes"/> is 0 (zero), this read operation will be completed without waiting for available data in the stream.
    /// </remarks>
    public static int ReadAtLeast(this Stream stream, Span<byte> buffer, int minimumBytes, bool throwOnEndOfStream = true)
    {
        ModernStream.ValidateReadAtLeastArguments(buffer.Length, minimumBytes);

        return stream.ReadAtLeastCore(buffer, minimumBytes, throwOnEndOfStream);
    }

    // No argument checking is done here. It is up to the caller.
    private static int ReadAtLeastCore(this Stream stream, Span<byte> buffer, int minimumBytes, bool throwOnEndOfStream)
    {
        Debug.Assert(minimumBytes <= buffer.Length);

        int totalRead = 0;
        while (totalRead < minimumBytes)
        {
            int read = stream.Read(buffer[totalRead..]);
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

    /// <summary>
    /// Asynchronously reads bytes from the current stream, advances the position within the stream until the <paramref name="buffer"/> is filled,
    /// and monitors cancellation requests.
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="buffer">The buffer to write the data into.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous read operation.</returns>
    /// <exception cref="EndOfStreamException">
    /// The end of the stream is reached before filling the <paramref name="buffer"/>.
    /// </exception>
    /// <remarks>
    /// When <paramref name="buffer"/> is empty, this read operation will be completed without waiting for available data in the stream.
    /// </remarks>
    public static ValueTask ReadExactlyAsync(this Stream stream, Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        ValueTask<int> vt = stream.ReadAtLeastAsyncCore(buffer, buffer.Length, throwOnEndOfStream: true, cancellationToken);

        return new ValueTask(vt.AsTask());
    }

    /// <summary>
    /// Asynchronously reads <paramref name="count"/> number of bytes from the current stream, advances the position within the stream,
    /// and monitors cancellation requests.
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="buffer">The buffer to write the data into.</param>
    /// <param name="offset">The byte offset in <paramref name="buffer"/> at which to begin writing data from the stream.</param>
    /// <param name="count">The number of bytes to be read from the current stream.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous read operation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is outside the bounds of <paramref name="buffer"/>.
    /// -or-
    /// <paramref name="count"/> is negative.
    /// -or-
    /// The range specified by the combination of <paramref name="offset"/> and <paramref name="count"/> exceeds the
    /// length of <paramref name="buffer"/>.
    /// </exception>
    /// <exception cref="EndOfStreamException">
    /// The end of the stream is reached before reading <paramref name="count"/> number of bytes.
    /// </exception>
    /// <remarks>
    /// When <paramref name="count"/> is 0 (zero), this read operation will be completed without waiting for available data in the stream.
    /// </remarks>
    public static ValueTask ReadExactlyAsync(this Stream stream, byte[] buffer, int offset, int count, CancellationToken cancellationToken = default)
    {
        ModernStream.ValidateBufferArguments(buffer, offset, count);

        ValueTask<int> vt = stream.ReadAtLeastAsyncCore(buffer.AsMemory(offset, count), count, throwOnEndOfStream: true, cancellationToken);

        // transfer the ValueTask<int> to a ValueTask without allocating here.
        return new ValueTask(vt.AsTask());
    }

    /// <summary>
    /// Asynchronously reads at least a minimum number of bytes from the current stream, advances the position within the stream by the
    /// number of bytes read, and monitors cancellation requests.
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="buffer">The region of memory to write the data into.</param>
    /// <param name="minimumBytes">The minimum number of bytes to read into the buffer.</param>
    /// <param name="throwOnEndOfStream">
    /// <see langword="true"/> to throw an exception if the end of the stream is reached before reading <paramref name="minimumBytes"/> of bytes;
    /// <see langword="false"/> to return less than <paramref name="minimumBytes"/> when the end of the stream is reached.
    /// The default is <see langword="true"/>.
    /// </param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>
    /// A task that represents the asynchronous read operation. The value of its <see cref="ValueTask{TResult}.Result"/> property contains the
    /// total number of bytes read into the buffer. This is guaranteed to be greater than or equal to <paramref name="minimumBytes"/> when
    /// <paramref name="throwOnEndOfStream"/> is <see langword="true"/>. This will be less than <paramref name="minimumBytes"/> when the end
    /// of the stream is reached and <paramref name="throwOnEndOfStream"/> is <see langword="false"/>. This can be less than the number of
    /// bytes allocated in the buffer if that many bytes are not currently available.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="minimumBytes"/> is negative, or is greater than the length of <paramref name="buffer"/>.
    /// </exception>
    /// <exception cref="EndOfStreamException">
    /// <paramref name="throwOnEndOfStream"/> is <see langword="true"/> and the end of the stream is reached before reading
    /// <paramref name="minimumBytes"/> bytes of data.
    /// </exception>
    /// <remarks>
    /// When <paramref name="minimumBytes"/> is 0 (zero), this read operation will be completed without waiting for available data in the stream.
    /// </remarks>
    public static ValueTask<int> ReadAtLeastAsync(this Stream stream, Memory<byte> buffer, int minimumBytes, bool throwOnEndOfStream = true, CancellationToken cancellationToken = default)
    {
        ModernStream.ValidateReadAtLeastArguments(buffer.Length, minimumBytes);

        return stream.ReadAtLeastAsyncCore(buffer, minimumBytes, throwOnEndOfStream, cancellationToken);
    }

    // No argument checking is done here. It is up to the caller.
    [AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]
    private static async ValueTask<int> ReadAtLeastAsyncCore(this Stream stream, Memory<byte> buffer, int minimumBytes, bool throwOnEndOfStream, CancellationToken cancellationToken)
    {
        Debug.Assert(minimumBytes <= buffer.Length);

        int totalRead = 0;
        while (totalRead < minimumBytes)
        {
            int read = await stream.ReadAsync(buffer[totalRead..], cancellationToken).ConfigureAwait(false);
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
}
#endif