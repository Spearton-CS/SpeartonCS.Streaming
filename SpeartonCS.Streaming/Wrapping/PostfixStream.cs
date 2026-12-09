namespace SpeartonCS.Streaming.Wrapping;

/// <summary>
/// <see cref="ModernStream"/> from <see cref="UnderlyingStream"/>, but on write writes Postfix after input.
/// </summary>
[Obsolete("To be implemented")]
public abstract class PostfixStream
{
    public abstract Stream UnderlyingStream { get; }

    public abstract bool PostfixIsFixed { get; }
    public abstract ReadOnlyMemory<byte> FixedPostfix { get; }
}
