namespace SpeartonCS.Streaming;

/// <summary>
/// <see langword="interface"/> for generic-constainting or <see langword="is"/>-patterning on <see cref="Stream"/>s
/// </summary>
public interface ILengthableStream<TSelf>
    where TSelf : Stream, ILengthableStream<TSelf>
{
    /// <summary>
    /// Always when not <see cref="Stream.Close"/>d returns value
    /// </summary>
    public long Length { get; }
}

/// <summary>
/// <see langword="interface"/> for generic-constainting or <see langword="is"/>-patterning on <see cref="Stream"/>s
/// </summary>
public interface ISeekableStream<TSelf>
    where TSelf : Stream, ISeekableStream<TSelf>
{
    /// <summary>
    /// Always returns true when not <see cref="Stream.Close"/>d
    /// </summary>
    public bool CanSeek { get; }

    /// <summary>
    /// Always returns non-negative value when not <see cref="Stream.Close"/>d
    /// </summary>
    /// <param name="offset"></param>
    /// <param name="origin"></param>
    /// <returns></returns>
    public long Seek(long offset, SeekOrigin origin);
}

/// <summary>
/// <see langword="interface"/> for generic-constainting or <see langword="is"/>-patterning on <see cref="Stream"/>s
/// </summary>
public interface IReadableStream<TSelf>
    where TSelf : Stream, IReadableStream<TSelf>
{
    /// <summary>
    /// Always returns true when not <see cref="Stream.Close"/>d
    /// </summary>
    public bool CanRead { get; }
}

/// <summary>
/// <see langword="interface"/> for generic-constainting or <see langword="is"/>-patterning on <see cref="Stream"/>s
/// </summary>
/// <typeparam name="TSelf"></typeparam>
public interface IWriteableStream<TSelf>
    where TSelf : Stream, IWriteableStream<TSelf>
{
    /// <summary>
    /// Always returns true when not <see cref="Stream.Close"/>d
    /// </summary>
    public bool CanWrite { get; }
}

/// <summary>
/// <see langword="interface"/> for generic-constainting or <see langword="is"/>-patterning on <see cref="Stream"/>s
/// </summary>
/// <typeparam name="TSelf"></typeparam>
public interface IAsyncStream<TSelf>
    where TSelf : Stream, IAsyncStream<TSelf>
{

}