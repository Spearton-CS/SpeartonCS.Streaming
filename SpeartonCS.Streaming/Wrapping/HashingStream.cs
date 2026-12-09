namespace SpeartonCS.Streaming.Wrapping;

/// <summary>
/// <see cref="ModernStream"/> that calculates <see cref="Hash"/> incrementally when reading <see cref="UnderlyingStream"/>
/// </summary>
public abstract class HashingStream : ModernStream
{
    public abstract Stream UnderlyingStream { get; }
    public abstract byte[] Hash { get; protected set; }
}