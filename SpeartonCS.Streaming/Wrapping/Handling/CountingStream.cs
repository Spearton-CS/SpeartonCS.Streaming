using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Wrapping.Handling;

/// <summary>
/// <see cref="ModernStream"/> that counts <see cref="BytesRead"/> and <see cref="BytesWritten"/>
/// </summary>
public class CountingStream<TUnderlying> : WrappingStream<TUnderlying>, IWrappingStream<CountingStream<TUnderlying>, TUnderlying>
    where TUnderlying : Stream
{
    public CountingStream(TUnderlying underlying) : base(underlying ?? throw new ArgumentNullException(nameof(underlying))) { }

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public static CountingStream<TUnderlying> Wrap(TUnderlying underlying) => new(underlying);

    public long BytesRead { get; protected set; }
    public long BytesWritten { get; protected set; }

    #region Read

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int Read(Span<byte> buffer)
    {
        int read = base.Read(buffer);
        BytesRead += read;
        return read;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default)
    {
        int read = await base.ReadAsync(buffer, ct).ConfigureAwait(false);
        BytesRead += read;
        return read;
    }

    #endregion

    #region Write

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Write(ReadOnlySpan<byte> buffer)
    {
        base.Write(buffer);
        BytesWritten += buffer.Length;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken ct = default)
    {
        await base.WriteAsync(buffer, ct).ConfigureAwait(false);
        BytesWritten += buffer.Length;
    }

    #endregion
}