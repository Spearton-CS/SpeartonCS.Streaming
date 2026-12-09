using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Wrapping.Handling;

/// <summary>
/// <see cref="WrappingStream{TUnderlying}"/>, but <see cref="WrappingStream{TUnderlying}.UnderlyingStream"/> is got lazy on-demand (first Read or Write)
/// from the <see cref="Func{TResult}"/> or <see cref="Func{T, TResult}"/> where T - <see cref="CancellationToken"/>
/// 
/// IF YOUR <see cref="LazyGenerator"/> IS ASYNC - RECOMMENDED TO USE ONLY ASYNC-API OR BEFORE USE CALL <see cref="EnsureUnderlyingExistAsync(CancellationToken)"/>
/// </summary>
public class LazyStream<TUnderlying> : WrappingStream<TUnderlying>
    where TUnderlying : Stream
{
    /// <summary>
    /// Sets <see cref="LazyGenerator"/> without checks.
    /// </summary>
    /// <param name="lazyGenerator"></param>
    protected LazyStream(object lazyGenerator) : base(null!)
        => LazyGenerator = lazyGenerator;
    public LazyStream(Func<TUnderlying> sync) : this((object)sync ?? throw new ArgumentNullException(nameof(sync))) { }
    public LazyStream(Func<Task<TUnderlying>> async) : this((object)async ?? throw new ArgumentNullException(nameof(async))) { }
    public LazyStream(Func<ValueTask<TUnderlying>> asyncValue) : this((object)asyncValue ?? throw new ArgumentNullException(nameof(asyncValue))) { }
    public LazyStream(Func<CancellationToken, Task<TUnderlying>> async) : this((object)async ?? throw new ArgumentNullException(nameof(async))) { }
    public LazyStream(Func<CancellationToken, ValueTask<TUnderlying>> asyncValue) : this((object)asyncValue ?? throw new ArgumentNullException(nameof(asyncValue))) { }

    public object LazyGenerator { get; protected set; }
    public bool WrapperClosed { get; protected set; }
    public virtual void EnsureUnderlyingExist()
    {
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LazyStream<TUnderlying>));
        else if (UnderlyingStream is null)
        {
            if (LazyGenerator is Func<TUnderlying> sync)
                UnderlyingStream = sync();
            else if (LazyGenerator is Func<Task<TUnderlying>> async)
                UnderlyingStream = async().ConfigureAwait(false).GetAwaiter().GetResult();
            else if (LazyGenerator is Func<ValueTask<TUnderlying>> asyncValue)
            {
                var vt = asyncValue();
                UnderlyingStream =
                    vt.IsCompletedSuccessfully
                        ? vt.Result
                        : vt.AsTask().ConfigureAwait(false).GetAwaiter().GetResult();
            }
            else if (LazyGenerator is Func<CancellationToken, Task<TUnderlying>> asyncCancellable)
                UnderlyingStream = asyncCancellable(default).ConfigureAwait(false).GetAwaiter().GetResult();
            else if (LazyGenerator is Func<CancellationToken, ValueTask<TUnderlying>> asyncValueCancellable)
            {
                var vt = asyncValueCancellable(default);
                UnderlyingStream =
                    vt.IsCompletedSuccessfully
                        ? vt.Result
                        : vt.AsTask().ConfigureAwait(false).GetAwaiter().GetResult();
            }
            else
                throw new ArgumentException($"{nameof(LazyStream<TUnderlying>)}.{nameof(EnsureUnderlyingExist)} don't know this type of {nameof(LazyGenerator)}");

            if (UnderlyingStream is null)
                throw new NullReferenceException($"{nameof(LazyStream<TUnderlying>)}.{nameof(LazyGenerator)} returned null.");
        }
    }
    public virtual async ValueTask EnsureUnderlyingExistAsync(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (WrapperClosed)
            throw new ObjectDisposedException(nameof(LazyStream<TUnderlying>));
        else UnderlyingStream ??=
                (LazyGenerator is Func<TUnderlying> sync
                    ? sync()
                    : LazyGenerator is Func<Task<TUnderlying>> async
                        ? await async().ConfigureAwait(false)
                        : LazyGenerator is Func<ValueTask<TUnderlying>> asyncValue
                            ? await asyncValue().ConfigureAwait(false)
                            : LazyGenerator is Func<CancellationToken, Task<TUnderlying>> asyncCancellable
                                ? await asyncCancellable(ct).ConfigureAwait(false)
                                : LazyGenerator is Func<CancellationToken, ValueTask<TUnderlying>> asyncValueCancellable
                                    ? await asyncValueCancellable(ct).ConfigureAwait(false)
                                    : throw new ArgumentException($"{nameof(LazyStream<TUnderlying>)}.{nameof(EnsureUnderlyingExist)} don't know this type of {nameof(LazyGenerator)}"))
                ?? throw new NullReferenceException($"{nameof(LazyStream<TUnderlying>)}.{nameof(LazyGenerator)} returned null.");
    }

    #region Properties

    /// <inheritdoc/>
    public override bool CanRead
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get
        {
            EnsureUnderlyingExist();
            return UnderlyingStream.CanRead;
        }
    }
    /// <inheritdoc/>
    public override bool CanWrite
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get
        {
            EnsureUnderlyingExist();
            return UnderlyingStream.CanWrite;
        }
    }
    /// <inheritdoc/>
    public override bool CanSeek
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get
        {
            EnsureUnderlyingExist();
            return UnderlyingStream.CanSeek;
        }
    }
    /// <inheritdoc/>
    public override bool CanTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get
        {
            EnsureUnderlyingExist();
            return UnderlyingStream.CanTimeout;
        }
    }

    /// <inheritdoc/>
    public override int ReadTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get
        {
            EnsureUnderlyingExist();
            return base.ReadTimeout;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set
        {
            EnsureUnderlyingExist();
            base.ReadTimeout = value;
        }
    }
    /// <inheritdoc/>
    public override int WriteTimeout
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get
        {
            EnsureUnderlyingExist();
            return base.WriteTimeout;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set
        {
            EnsureUnderlyingExist();
            base.WriteTimeout = value;
        }
    }

    /// <inheritdoc/>
    public override long Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get
        {
            EnsureUnderlyingExist();
            return base.Length;
        }
    }

    /// <inheritdoc/>
    public override long Position
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        get
        {
            EnsureUnderlyingExist();
            return base.Position;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
        set
        {
            EnsureUnderlyingExist();
            base.Position = value;
        }
    }

    #endregion

    #region Manage

    public override void SetLength(long value)
    {
        base.SetLength(value);
    }
    public override long Seek(long offset, SeekOrigin origin)
    {
        return base.Seek(offset, origin);
    }

    public override void Close()
    {
        WrapperClosed = true;
        UnderlyingStream?.Close();
    }
    protected override void Dispose(bool disposing)
    {
        WrapperClosed = true;
        UnderlyingStream?.Dispose();
    }
    public override ValueTask DisposeAsync()
    {
        WrapperClosed = true;
        return UnderlyingStream?.DisposeAsync() ?? ValueTask.CompletedTask;
    }

    public override void Flush()
    {
        base.Flush();
    }
    public override Task FlushAsync(CancellationToken cancellationToken)
    {
        return base.FlushAsync(cancellationToken);
    }

    #endregion

    #region Read

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int Read(Span<byte> buffer)
    {
        EnsureUnderlyingExist();
        return base.Read(buffer);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default)
    {
        await EnsureUnderlyingExistAsync(ct);
        return await base.ReadAsync(buffer, ct);
    }

    #endregion

    #region Write

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override void Write(ReadOnlySpan<byte> buffer)
    {
        EnsureUnderlyingExist();
        base.Write(buffer);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken ct = default)
    {
        await EnsureUnderlyingExistAsync(ct);
        await base.WriteAsync(buffer, ct);
    }

    #endregion
}