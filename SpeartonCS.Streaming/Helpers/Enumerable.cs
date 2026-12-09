using System.Collections;

namespace SpeartonCS.Streaming.Helpers;

internal sealed class SingleEnumerator<T> : IEnumerable<T>, IEnumerator<T>
{
    private T value;
    private int current = -1;

    public SingleEnumerator(T value) => this.value = value;

    public T Current => current switch
    {
        0 => value,
        int.MaxValue => throw new ObjectDisposedException(nameof(SingleEnumerator<T>)),
        _ => throw new InvalidOperationException("MoveNext wasn't called or Reset after reaching the end")
    };
    object? IEnumerator.Current => Current;

    public void Dispose()
    {
        current = default!;
        current = int.MaxValue;
    }

    public bool MoveNext()
    {
        if (current == int.MaxValue)
            throw new ObjectDisposedException(nameof(SingleEnumerator<T>));
        return ++current != 1;
    }

    public void Reset()
    {
        if (current == int.MaxValue)
            throw new ObjectDisposedException(nameof(SingleEnumerator<T>));
        current = -1;
    }

    public IEnumerator<T> GetEnumerator() => this;
    IEnumerator IEnumerable.GetEnumerator() => this;
}
internal sealed class DoubleEnumerator<T> : IEnumerable<T>, IEnumerator<T>
{
    private T first, second;
    private int current = -1;

    public DoubleEnumerator(T first, T second)
    {
        this.first = first;
        this.second = second;
    }

    public T Current => current switch
    {
        0 => first,
        1 => second,
        int.MaxValue => throw new ObjectDisposedException(nameof(DoubleEnumerator<T>)),
        _ => throw new InvalidOperationException("MoveNext wasn't called or Reset after reaching the end")
    };
    object? IEnumerator.Current => Current;

    public void Dispose()
    {
        first = default!; second = default!;
        current = int.MaxValue;
    }

    public bool MoveNext()
    {
        if (current == int.MaxValue)
            throw new ObjectDisposedException(nameof(DoubleEnumerator<T>));
        return ++current != 2;
    }

    public void Reset()
    {
        if (current == int.MaxValue)
            throw new ObjectDisposedException(nameof(DoubleEnumerator<T>));
        current = -1;
    }

    public IEnumerator<T> GetEnumerator() => this;
    IEnumerator IEnumerable.GetEnumerator() => this;
}