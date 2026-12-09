namespace SpeartonCS.Streaming.Wrapping.Mutating;

/// <summary>
/// <see cref="WrappingStream{TUnderlying}"/> that transforms input and output (e.g.: XOR) to/from <see cref="WrappingStream{TUnderlying}.UnderlyingStream"/>
/// </summary>
public abstract class TransformStream<TUnderlying> : WrappingStream<TUnderlying>
    where TUnderlying : Stream
{
    /// <summary>
    /// Sets <see cref="WrappingStream{TUnderlying}.UnderlyingStream"/> without checks.
    /// </summary>
    /// <param name="underlying"></param>
    protected TransformStream(TUnderlying underlying) : base(underlying) { }

    public abstract bool CanCalculateTransformedLength { get; }
    public abstract long CalculateTransformedLength(ReadOnlySpan<byte> input);
    public abstract ValueTask<long> CalculateTransformedLengthAsync(ReadOnlyMemory<byte> input, CancellationToken ct = default);
}