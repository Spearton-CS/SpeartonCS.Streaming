namespace SpeartonCS.Streaming.Wrapping.Handling;

/// <summary>
/// <see cref="WrappingStream{TUnderlying}"/>, but limited by <see cref="SubStart"/> and <see cref="SubLength"/>
/// </summary>
[Obsolete("To be implemented")]
public class SubStream<TUnderlying> : WrappingStream<TUnderlying>
    where TUnderlying : Stream
{
    /// <summary>
    /// Sets <see cref="WrappingStream{TUnderlying}.UnderlyingStream"/> without checks.
    /// </summary>
    /// <param name="underlying"></param>
    protected SubStream(TUnderlying underlying) : base(underlying) { }

    public long SubStart { get; protected set; }
    public long SubLength { get; protected set; }
}