namespace SpeartonCS.Streaming.Wrapping.Mutating;

/// <summary>
/// <see cref="WrappingStream{TUnderlying}"/>, but on write writes Prefix, then input and Postfix after it.
/// </summary>
[Obsolete("To be implemented")]
public abstract class PrePostfixStream<TUnderlying> : WrappingStream<TUnderlying>
    where TUnderlying : Stream
{
    /// <summary>
    /// Sets <see cref="WrappingStream{TUnderlying}.UnderlyingStream"/> without checks.
    /// </summary>
    /// <param name="underlying"></param>
    protected PrePostfixStream(TUnderlying underlying) : base(underlying) { }

    public abstract bool PrefixIsFixed { get; }
    public abstract ReadOnlyMemory<byte> FixedPrefix { get; }

    public abstract PrefixStream<TUnderlying> AsPrefixStream();
    public abstract PostfixStream<TUnderlying> AsPostfixStream();
}