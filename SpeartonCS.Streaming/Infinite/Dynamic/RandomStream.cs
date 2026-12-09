using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Infinite.Dynamic;

/// <summary>
/// <see cref="GeneratorStream"/> that always fills <see cref="Random.NextBytes(Span{byte})"/> when reading. Can't write
/// </summary>
public class RandomStream : GeneratorStream, IReadableStream<RandomStream>, IInfiniteStream<RandomStream>
{
    public RandomStream() : this(Random.Shared) { }
    public RandomStream(Random generatorRandom) : base(GeneratorRandomFunc, GeneratorRandomAsyncFunc)
        => GeneratorRandom = generatorRandom;

    public Random GeneratorRandom { get; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int ReadByte() => GeneratorRandom.Next(0, 256);
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int Read(Span<byte> buffer)
    {
        GeneratorRandom.NextBytes(buffer);
        return buffer.Length;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled<int>(cancellationToken);
        GeneratorRandom.NextBytes(buffer.AsSpan(offset, count));
        return Task.FromResult(count);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
            return ValueTask.FromCanceled<int>(cancellationToken);
        GeneratorRandom.NextBytes(buffer.Span);
        return ValueTask.FromResult(buffer.Length);
    }

    public static int GeneratorRandomFunc(GeneratorStream self, Span<byte> output)
    {
        Random rng = Random.Shared;
        if (self is RandomStream selfTyped)
            rng = selfTyped.GeneratorRandom;
        rng.NextBytes(output);
        return output.Length;
    }
    /// <summary>
    /// Now it's equal to <see cref="GeneratorStream.GeneratorFalseAsyncFunc(GeneratorStream, Memory{byte})"/>
    /// </summary>
    /// <param name="self"></param>
    /// <param name="output"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public static ValueTask<int> GeneratorRandomAsyncFunc(GeneratorStream self, Memory<byte> output, CancellationToken ct = default)
        => ct.IsCancellationRequested ? ValueTask.FromCanceled<int>(ct) : ValueTask.FromResult(GeneratorRandomFunc(self, output.Span));
}