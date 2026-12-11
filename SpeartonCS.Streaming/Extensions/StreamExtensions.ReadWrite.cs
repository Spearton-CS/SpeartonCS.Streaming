//READ|WRITE
using System.Buffers;

namespace SpeartonCS.Streaming.Extensions;

/// <summary>
/// <see cref="Stream"/> and <see cref="ModernStream"/>-family extensions
/// </summary>
public static partial class StreamExtensions
{
    #region Read|Write stream, also async

    /// <summary>
    /// No-validation function.
    /// 
    /// It's just <see cref="Stream.Read(Span{byte})"/> <![CDATA[->]]> <see cref="Stream.Write(ReadOnlySpan{byte})"/> cycle while <see cref="Stream.Read(Span{byte})"/> returns <![CDATA[>]]> 0 and read <![CDATA[<]]> count
    /// </summary>
    /// <param name="input"></param>
    /// <param name="output"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <returns></returns>
    public static long ReadAbstract(Stream input, Stream output, long count, int temporalBufferSize, bool autoFlush)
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
    /// <summary>
    /// No-validation function.
    /// 
    /// It's just <see cref="Stream.ReadAsync(Memory{byte}, CancellationToken)"/> <![CDATA[->]]> <see cref="Stream.WriteAsync(ReadOnlyMemory{byte}, CancellationToken)"/> cycle while <see cref="Stream.ReadAsync(Memory{byte}, CancellationToken)"/> returns <![CDATA[>]]> 0 and read <![CDATA[<]]> count
    /// </summary>
    /// <param name="input"></param>
    /// <param name="output"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public static async ValueTask<long> ReadAbstractAsync(Stream input, Stream output, long count, int temporalBufferSize, bool autoFlush, CancellationToken ct)
    {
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

    /// <summary>
    /// Validation function for <see cref="ReadAbstract(Stream, Stream, long, int, bool)"/> and <see cref="ReadAbstractAsync(Stream, Stream, long, int, bool, CancellationToken)"/>
    /// </summary>
    /// <param name="input"></param>
    /// <param name="output"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> <![CDATA[<]]> 0 || <paramref name="temporalBufferSize"/> <![CDATA[<=]]> 0</exception>
    /// <exception cref="InvalidOperationException"><paramref name="input"/> !<see cref="Stream.CanRead"/> || <paramref name="output"/> !<see cref="Stream.CanWrite"/></exception>
    public static void ValidateReadAbstractArguments(Stream input, Stream output, long count, int temporalBufferSize, bool autoFlush)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Must be non-negative (>= 0)");
        else if (temporalBufferSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(temporalBufferSize), "Must be positive (> 0)");
        else if (!input.CanRead)
            throw new NotSupportedException("Input Stream can't read");
        else if (!output.CanWrite)
            throw new NotSupportedException("Output Stream can't write");
    }

    /// <summary>
    /// if <paramref name="input"/> is <see cref="ModernStream"/> then <see cref="ModernStream.Read(Stream, long, int, bool)"/>,
    /// else <see cref="ValidateReadAbstractArguments(Stream, Stream, long, int, bool)"/> + <see cref="ReadAbstract(Stream, Stream, long, int, bool)"/>
    /// </summary>
    /// <param name="input"></param>
    /// <param name="output"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <returns>Count of read bytes</returns>
    public static long Read(this Stream input, Stream output, long count, int temporalBufferSize = 8192, bool autoFlush = true)
    {
        if (input is ModernStream modernInput)
            return modernInput.Read(output, count, temporalBufferSize, autoFlush);
        else
        {
            ValidateReadAbstractArguments(input, output, count, temporalBufferSize, autoFlush);
            if (count == 0)
                return 0L;
            else
                return ReadAbstract(input, output, count, temporalBufferSize, autoFlush);
        }
    }

    /// <summary>
    /// if <paramref name="input"/> is <see cref="ModernStream"/> then <see cref="ModernStream.Read(Stream, long, int, bool)"/>,
    /// else <see cref="ValidateReadAbstractArguments(Stream, Stream, long, int, bool)"/> + <see cref="ReadAbstractAsync(Stream, Stream, long, int, bool, CancellationToken)"/>
    /// </summary>
    /// <param name="input"></param>
    /// <param name="output"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <param name="ct"></param>
    /// <returns>Count of read bytes</returns>
    public static ValueTask<long> ReadAsync(this Stream input, Stream output, long count, int temporalBufferSize = 8192, bool autoFlush = true, CancellationToken ct = default)
    {
        if (input is ModernStream modernInput)
            return modernInput.ReadAsync(output, count, temporalBufferSize, autoFlush, ct);
        else
        {
            ValidateReadAbstractArguments(input, output, count, temporalBufferSize, autoFlush);
            if (ct.IsCancellationRequested)
                return ValueTask.FromCanceled<long>(ct);
            else if (count == 0)
                return ValueTask.FromResult(0L);
            else
                return ReadAbstractAsync(input, output, count, temporalBufferSize, autoFlush, ct);
        }
    }

    /// <summary>
    /// if <paramref name="output"/> is <see cref="ModernStream"/> then <see cref="ModernStream.Write(Stream, long, int, bool)"/>,
    /// else if <paramref name="input"/> is <see cref="ModernStream"/> then <see cref="ModernStream.Read(Stream, long, int, bool)"/>,
    /// else <see cref="ValidateReadAbstractArguments(Stream, Stream, long, int, bool)"/> + <see cref="ReadAbstract(Stream, Stream, long, int, bool)"/>
    /// </summary>
    /// <param name="output"></param>
    /// <param name="input"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <returns>Count of written bytes</returns>
    public static long Write(this Stream output, Stream input, long count, int temporalBufferSize = 8192, bool autoFlush = true)
    {
        if (output is ModernStream modernOutput)
            return modernOutput.Write(input, count, temporalBufferSize, autoFlush);
        else if (input is ModernStream modernInput)
            return modernInput.Read(output, count, temporalBufferSize, autoFlush);
        else
        {
            ValidateReadAbstractArguments(input, output, count, temporalBufferSize, autoFlush);
            if (count == 0)
                return 0;
            else
                return ReadAbstract(input, output, count, temporalBufferSize, autoFlush);
        }
    }

    /// <summary>
    /// if <paramref name="output"/> is <see cref="ModernStream"/> then <see cref="ModernStream.Write(Stream, long, int, bool)"/>,
    /// else if <paramref name="input"/> is <see cref="ModernStream"/> then <see cref="ModernStream.Read(Stream, long, int, bool)"/>,
    /// else <see cref="ValidateReadAbstractArguments(Stream, Stream, long, int, bool)"/> + <see cref="ReadAbstract(Stream, Stream, long, int, bool)"/>
    /// </summary>
    /// <param name="output"></param>
    /// <param name="input"></param>
    /// <param name="count"></param>
    /// <param name="temporalBufferSize"></param>
    /// <param name="autoFlush"></param>
    /// <param name="ct"></param>
    /// <returns>Count of written bytes</returns>
    public static ValueTask<long> WriteAsync(this Stream output, Stream input, long count, int temporalBufferSize = 8192, bool autoFlush = true, CancellationToken ct = default)
    {
        if (output is ModernStream modernOutput)
            return modernOutput.WriteAsync(input, count, temporalBufferSize, autoFlush, ct);
        else if (input is ModernStream modernInput)
            return modernInput.ReadAsync(output, count, temporalBufferSize, autoFlush, ct);
        else
        {
            ValidateReadAbstractArguments(input, output, count, temporalBufferSize, autoFlush);
            if (ct.IsCancellationRequested)
                return ValueTask.FromCanceled<long>(ct);
            else if (count == 0)
                return ValueTask.FromResult(0L);
            else
                return ReadAbstractAsync(input, output, count, temporalBufferSize, autoFlush, ct);
        }
    }

    #endregion
}