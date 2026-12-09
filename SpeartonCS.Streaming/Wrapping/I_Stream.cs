namespace SpeartonCS.Streaming.Wrapping;

/// <summary>
/// <see langword="interface"/> for generic-constainting or <see langword="is"/>-patterning on <see cref="Stream"/>s
/// </summary>
/// <typeparam name="TSelf"></typeparam>
/// <typeparam name="TUnderlying"></typeparam>
public interface IWrappingStream<TSelf, TUnderlying>
    where TSelf : WrappingStream<TUnderlying>, IWrappingStream<TSelf, TUnderlying>
    where TUnderlying : Stream
{
#if NET7_0_OR_GREATER
    ///// <summary>
    ///// Indicates when <see cref="Wrap(Stream)"/> is implemented and able to use.
    ///// </summary>
    //public abstract static bool WrapImplemented { get; }
    /// <summary>
    /// Simplest way to wrap. Means default or none parameters.
    /// </summary>
    public abstract static TSelf Wrap(TUnderlying underlying);
#endif
}