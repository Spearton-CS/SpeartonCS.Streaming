namespace SpeartonCS.Streaming.Wrapping.Mutating;

/// <summary>
/// <see cref="WrappingStream{TUnderlying}"/>, but on write writes Postfix after input.
/// </summary>
[Obsolete("To be implemented")]
public abstract class PostfixStream<TUnderlying> : WrappingStream<TUnderlying>
    where TUnderlying : Stream
{
    /// <summary>
    /// Sets <see cref="WrappingStream{TUnderlying}.UnderlyingStream"/> without checks.
    /// </summary>
    /// <param name="underlying"></param>
    protected PostfixStream(TUnderlying underlying) : base(underlying) { }

    public abstract bool PostfixIsFixed { get; }
    public abstract ReadOnlyMemory<byte> FixedPostfix { get; }
}
