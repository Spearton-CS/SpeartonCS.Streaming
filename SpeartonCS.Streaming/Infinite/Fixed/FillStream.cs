using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Infinite.Fixed;

/// <summary>
/// <see cref="ModernStream"/> that always fills <see cref="FillByte"/> when reading. Can't write
/// </summary>
public class FillStream : ModernStream, IReadableStream<FillStream>, IInfiniteStream<FillStream>
{
    public FillStream(byte fillByte) => FillByte = fillByte;
    public static readonly FillStream
        Zero = new(0),
        One = new(1),
        Max = new(255);

    public byte FillByte { get; protected set; }

    #region Properties

    /// <inheritdoc/>
    public override bool CanRead
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => true;
    }
    /// <inheritdoc/>
    public override bool CanSeek
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => false;
    }
    /// <inheritdoc/>
    public override bool CanWrite
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => false;
    }

    /// <inheritdoc/>
    public override long Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => throw new NotSupportedException();
    }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void SetLength(long value) => throw new NotSupportedException();
    
    /// <inheritdoc/>
    public override long Position
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => throw new NotSupportedException();
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set => throw new NotSupportedException();
    }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    #endregion

    #region Manage

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Flush() { }
    
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override Task FlushAsync(CancellationToken cancellationToken) => cancellationToken.IsCancellationRequested ? Task.FromCanceled(cancellationToken) : Task.CompletedTask;

    #endregion

    #region Read

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int ReadByte() => FillByte;
    
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int Read(Span<byte> buffer)
    {
        buffer.Fill(FillByte);
        return buffer.Length;
    }

    #endregion

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Write(ReadOnlySpan<byte> buffer) => throw new NotSupportedException();

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator FillStream(ZeroStream _) => new(0);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator FillStream(byte fill) => fill switch
    {
        0 => Zero,
        1 => One,
        255 => Max,
        _ => new(fill)
    };
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator byte(FillStream stream) => stream.FillByte;

    #endregion
}