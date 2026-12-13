using SpeartonCS.Streaming.Helpers;

using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Compositing.Mirrored;

/// <summary>
/// <see cref="CompositingStream{TInput, TOutput}"/> that writes <typeparamref name="TBackup"/> when reads <typeparamref name="TSource"/>.
/// On write uses both <typeparamref name="TSource"/> and <typeparamref name="TBackup"/>
/// </summary>
public class BackupingStream<TSource, TBackup> : CompositingStream<TSource, Stream>
    where TSource : Stream
    where TBackup : Stream
{
    public BackupingStream(TSource source, TBackup backup)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));
        ArgumentNullException.ThrowIfNull(backup, nameof(backup));
        if (!source.CanRead && !source.CanWrite)
            throw new ArgumentException("SourceStream can't read OR write", nameof(source));
        if (!backup.CanWrite)
            throw new ArgumentException("BackupStream can't write");
        UnderlyingSourceStream = source;
        UnderlyingBackupStream = backup;
    }

    public TSource UnderlyingSourceStream { get; protected set; }
    public TBackup UnderlyingBackupStream { get; protected set; }

    #region Properties

    /// <inheritdoc/>
    public override bool CanRead
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingSourceStream.CanRead;
    }
    /// <inheritdoc/>
    public override bool CanWrite
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingSourceStream.CanWrite;
    }
    /// <inheritdoc/>
    public override bool CanSeek
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingSourceStream.CanSeek && UnderlyingBackupStream.CanSeek;
    }

    /// <inheritdoc/>
    public override bool CanTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingSourceStream.CanTimeout && UnderlyingBackupStream.CanTimeout;
    }
    /// <inheritdoc/>
    public override int ReadTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingSourceStream.ReadTimeout;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set
        {
            UnderlyingSourceStream.ReadTimeout = value;
            UnderlyingBackupStream.ReadTimeout = value;
        }
    }
    /// <inheritdoc/>
    public override int WriteTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingSourceStream.WriteTimeout;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set
        {
            UnderlyingSourceStream.WriteTimeout = value;
            UnderlyingBackupStream.WriteTimeout = value;
        }
    }

    /// <inheritdoc/>
    public override long Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingSourceStream.Length;
    }
    /// <inheritdoc/>
    public override long Seek(long offset, SeekOrigin origin)
    {
        if (!CanSeek) throw new NotSupportedException("BackupingStream can't Seek");
        long result = UnderlyingSourceStream.Seek(offset, origin);
        UnderlyingBackupStream.Seek(offset, origin);
        return result;
    }
    
    /// <inheritdoc/>
    public override long Position
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get => UnderlyingSourceStream.Position;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set
        {
            UnderlyingSourceStream.Position = value;
            UnderlyingBackupStream.Position = value;
        }
    }
    /// <inheritdoc/>
    public override void SetLength(long value)
    {
        UnderlyingSourceStream.SetLength(value);
        UnderlyingBackupStream.SetLength(value);
    }

    #endregion

    #region CompositingStream

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override IEnumerable<TSource> AsInputEnumerable() => new SingleEnumerator<TSource>(UnderlyingSourceStream);
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override IEnumerator<TSource> GetInputEnumerator() => new SingleEnumerator<TSource>(UnderlyingSourceStream);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override IEnumerable<Stream> AsOutputEnumerable() => new SingleEnumerator<TBackup>(UnderlyingBackupStream);
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override IEnumerator<Stream> GetOutputEnumerator() => new SingleEnumerator<TBackup>(UnderlyingBackupStream);

    #endregion

    #region Manage

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Flush()
    {
        UnderlyingSourceStream.Flush();
        UnderlyingBackupStream.Flush();
    }
    /// <inheritdoc/>
    public override async Task FlushAsync(CancellationToken cancellationToken)
    {
        await UnderlyingSourceStream.FlushAsync(cancellationToken).ConfigureAwait(false);
        await UnderlyingBackupStream.FlushAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Close()
    {
        UnderlyingSourceStream.Close();
        UnderlyingBackupStream.Close();
    }
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    protected override void Dispose(bool disposing)
    {
        UnderlyingSourceStream.Dispose();
        UnderlyingBackupStream.Dispose();
    }
    /// <inheritdoc/>
    public override async ValueTask DisposeAsync()
    {
        await UnderlyingSourceStream.DisposeAsync().ConfigureAwait(false);
        await UnderlyingBackupStream.DisposeAsync().ConfigureAwait(false);
    }

    #endregion

    #region Read

    /// <inheritdoc/>
    public override int Read(Span<byte> buffer)
    {
        int read = UnderlyingSourceStream.Read(buffer);
        UnderlyingBackupStream.Write(buffer);
        return read;
    }

    /// <inheritdoc/>
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        int read = await UnderlyingSourceStream.ReadAsync(buffer, default).ConfigureAwait(false);
        await UnderlyingBackupStream.WriteAsync(buffer, default).ConfigureAwait(false);
        return read;
    }

    #endregion

    #region Write

    /// <inheritdoc/>
    public override void Write(ReadOnlySpan<byte> buffer)
    {
        UnderlyingSourceStream.Write(buffer);
        UnderlyingBackupStream.Write(buffer);
    }

    /// <inheritdoc/>
    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested(); 
        await UnderlyingSourceStream.WriteAsync(buffer, default).ConfigureAwait(false);
        await UnderlyingBackupStream.WriteAsync(buffer, default).ConfigureAwait(false);
    }

    #endregion
}