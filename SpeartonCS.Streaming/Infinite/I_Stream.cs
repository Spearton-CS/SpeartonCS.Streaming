namespace SpeartonCS.Streaming.Infinite;

public interface IInfiniteStream<TSelf>
    where TSelf : Stream, IInfiniteStream<TSelf>
{

}