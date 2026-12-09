namespace SpeartonCS.Streaming.Compositing;

/// <summary>
/// <see cref="ModernStream"/> that compositing <typeparamref name="TInput"/> and <typeparamref name="TOutput"/>, can be multiple input or/and multiple output.
/// </summary>
/// <typeparam name="TInput"></typeparam>
/// <typeparam name="TOutput"></typeparam>
public abstract class CompositingStream<TInput, TOutput> : ModernStream
    where TInput : Stream
    where TOutput : Stream
{
    /// <summary>
    /// Wraps this <see cref="CompositingStream{TInput, TOutput}"/> as <see cref="IEnumerable{T}"/> of <typeparamref name="TInput"/>
    /// </summary>
    /// <returns></returns>
    public abstract IEnumerable<TInput> AsInputEnumerable();
    /// <summary>
    /// Wraps this <see cref="CompositingStream{TInput, TOutput}"/> as <see cref="IEnumerable{T}"/> of <typeparamref name="TOutput"/>
    /// </summary>
    /// <returns></returns>
    public abstract IEnumerable<TOutput> AsOutputEnumerable();

    /// <summary>
    /// Enumerates <typeparamref name="TInput"/>s of this <see cref="CompositingStream{TInput, TOutput}"/>. As default it's <see cref="AsInputEnumerable"/>.<see cref="IEnumerable{T}.GetEnumerator"/>
    /// </summary>
    /// <returns></returns>
    public virtual IEnumerator<TInput> GetInputEnumerator() => AsInputEnumerable().GetEnumerator();
    /// <summary>
    /// Enumerates <typeparamref name="TOutput"/>s of this <see cref="CompositingStream{TInput, TOutput}"/>. As default it's <see cref="AsOutputEnumerable"/>.<see cref="IEnumerable{T}.GetEnumerator"/>
    /// </summary>
    /// <returns></returns>
    public virtual IEnumerator<TOutput> GetOutputEnumerator() => AsOutputEnumerable().GetEnumerator();
}