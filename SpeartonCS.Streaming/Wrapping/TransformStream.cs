namespace SpeartonCS.Streaming.Wrapping;

/// <summary>
/// <see cref="ModernStream"/> that transforms input and output (e.g.: XOR) to/from <see cref="UnderlyingStream"/>
/// </summary>
public abstract class TransformStream : ModernStream
{
    public abstract Stream UnderlyingStream { get; }

    public abstract bool CanCalculateTransformedLength { get; }
    public abstract long CalculateTransformedLength(ReadOnlySpan<byte> input);
    public abstract ValueTask<long> CalculateTransformedLengthAsync(ReadOnlyMemory<byte> input, CancellationToken ct = default);
}