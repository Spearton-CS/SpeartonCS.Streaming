namespace SpeartonCS.Streaming.Wrapping.Handling;

/// <summary>
/// <see cref="WrappingStream{TUnderlying}"/> that calculates <see cref="Hash"/> incrementally when reading <see cref="UnderlyingStream"/>
/// </summary>
public abstract class HashingStream<TUnderlying> : WrappingStream<TUnderlying>
    where TUnderlying : Stream
{
    /// <summary>
    /// Sets <see cref="WrappingStream{TUnderlying}.UnderlyingStream"/> without checks.
    /// </summary>
    /// <param name="underlying"></param>
    protected HashingStream(TUnderlying underlying) : base(underlying) { }

    public abstract ReadOnlyMemory<byte> Hash { get; protected set; }
}