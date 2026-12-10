namespace SpeartonCS.Streaming.Wrapping.Mutating;

/// <summary>
/// <see cref="WrappingStream{TUnderlying}"/>, but on write writes Prefix, then input.
/// </summary>
public abstract class PrefixStream<TUnderlying> : WrappingStream<TUnderlying>
    where TUnderlying : Stream
{
    /// <summary>
    /// Sets <see cref="WrappingStream{TUnderlying}.UnderlyingStream"/> without checks.
    /// </summary>
    /// <param name="underlying"></param>
    protected PrefixStream(TUnderlying underlying) : base(underlying) { }

    public abstract bool PrefixIsFixed { get; }
    public abstract ReadOnlyMemory<byte> FixedPrefix { get; }

    public abstract bool TryCalcPrefixSize();
}