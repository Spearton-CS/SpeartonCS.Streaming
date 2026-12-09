namespace SpeartonCS.Streaming.Wrapping;

/// <summary>
/// <see cref="ModernStream"/> from <see cref="UnderlyingStream"/>, but on write writes Prefix, then input.
/// </summary>
[Obsolete("To be implemented")]
public abstract class PrefixStream
{
    public abstract Stream UnderlyingStream { get; }

    public abstract bool PrefixIsFixed { get; }
    public abstract ReadOnlyMemory<byte> FixedPrefix { get; }
}