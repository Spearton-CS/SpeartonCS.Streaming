namespace SpeartonCS.Streaming.Wrapping;

/// <summary>
/// <see cref="ModernStream"/> from <see cref="UnderlyingStream"/>, but on write writes Prefix, then input and Postfix after it.
/// </summary>
[Obsolete("To be implemented")]
public abstract class PrePostfixStream
{
    public abstract Stream UnderlyingStream { get; }

    public abstract bool PrefixIsFixed { get; }
    public abstract ReadOnlyMemory<byte> FixedPrefix { get; }

    public abstract PrefixStream AsPrefixStream();
    public abstract PostfixStream AsPostfixStream();
}