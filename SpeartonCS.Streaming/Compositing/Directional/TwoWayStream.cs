using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Compositing.Directional;

/// <summary>
/// <see cref="CompositingStream{TInput, TOutput}"/> that writes to <see cref="OutputStream"/>, but reads from <see cref="InputStream"/>
/// </summary>
public class TwoWayStream<TInput, TOutput> : CompositingStream<TInput, TOutput>
    where TInput : Stream
    where TOutput : Stream
{
    public TwoWayStream(TInput input, TOutput output)
    {
        ArgumentNullException.ThrowIfNull(input, nameof(input));
        ArgumentNullException.ThrowIfNull(output, nameof(output));
        if (!input.CanRead) throw new ArgumentException("Input isn't readable", nameof(input));
        if (!output.CanWrite) throw new ArgumentException("Output isn't writeable", nameof(output));

        InputStream = input;
        OutputStream = output;
    }

    public TInput InputStream { get; protected set; }
    public TOutput OutputStream { get; protected set; }

    #region Composition

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override IEnumerable<TInput> AsInputEnumerable() => new Helpers.SingleEnumerator<TInput>(InputStream);
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override IEnumerator<TInput> GetInputEnumerator() => new Helpers.SingleEnumerator<TInput>(InputStream);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override IEnumerable<TOutput> AsOutputEnumerable() => new Helpers.SingleEnumerator<TOutput>(OutputStream);
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override IEnumerator<TOutput> GetOutputEnumerator() => new Helpers.SingleEnumerator<TOutput>(OutputStream);

    #endregion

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
        get => true;
    }

    /// <inheritdoc/>
    public override bool CanTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => InputStream.CanTimeout && OutputStream.CanTimeout;
    }
    /// <inheritdoc/>
    public override int ReadTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => InputStream.ReadTimeout;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set => InputStream.ReadTimeout = value;
    }
    /// <inheritdoc/>
    public override int WriteTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => OutputStream.WriteTimeout;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set => OutputStream.WriteTimeout = value;
    }

    /// <inheritdoc/>
    public override long Length
    {
        get => throw new NotSupportedException();
    }
    /// <inheritdoc/>
    public override void SetLength(long value) => throw new NotSupportedException();
    
    /// <inheritdoc/>
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }
    /// <inheritdoc/>
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    #endregion

    #region Manage

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Close()
    {
        InputStream.Close();
        OutputStream.Close();
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    protected override void Dispose(bool disposing)
    {
        InputStream.Dispose();
        OutputStream.Dispose();
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override async ValueTask DisposeAsync()
    {
        await InputStream.DisposeAsync();
        await OutputStream.DisposeAsync();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Flush() => OutputStream.Flush();
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override Task FlushAsync(CancellationToken cancellationToken) => OutputStream.FlushAsync(cancellationToken);

    #endregion

    #region Read

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int Read(Span<byte> buffer) => InputStream.Read(buffer);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default) => InputStream.ReadAsync(buffer, ct);

    #endregion

    #region Write

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Write(ReadOnlySpan<byte> buffer) => OutputStream.Write(buffer);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken ct = default) => OutputStream.WriteAsync(buffer, ct);

    #endregion
}