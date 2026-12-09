using System.Runtime.CompilerServices;

namespace SpeartonCS.Streaming.Infinite.Dynamic;

/// <summary>
/// <see cref="ModernStream"/> that always fills result of <see cref="GeneratorFunc"/> and <see cref="GeneratorAsyncFunc"/> when reading. Can't write
/// </summary>
public class GeneratorStream : ModernStream, IReadableStream<GeneratorStream>, IInfiniteStream<GeneratorStream>
{
    public GeneratorStream(GeneratorFuncDelegate generatorFunc, GeneratorFuncAsyncDelegate? generatorAsyncFunc = null)
    {
        GeneratorFunc = generatorFunc;
        GeneratorAsyncFunc = generatorAsyncFunc ?? GeneratorFalseAsyncFunc;
    }

    public GeneratorFuncDelegate GeneratorFunc { get; }
    public GeneratorFuncAsyncDelegate GeneratorAsyncFunc { get; }

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;

    public override long Length => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void Flush() { }
    public override Task FlushAsync(CancellationToken cancellationToken) => cancellationToken.IsCancellationRequested ? Task.FromCanceled(cancellationToken) : Task.CompletedTask;

    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override int Read(Span<byte> buffer) => GeneratorFunc(this, buffer);
    [MethodImpl(MethodImplOptions.AggressiveInlining)] //When type known by compiler it probably can see this attribute
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        => GeneratorAsyncFunc(this, buffer, cancellationToken);

    public override void Write(ReadOnlySpan<byte> buffer) => throw new NotSupportedException();

    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default) => ValueTask.FromException(new NotSupportedException());

    public static ValueTask<int> GeneratorFalseAsyncFunc(GeneratorStream self, Memory<byte> output, CancellationToken ct = default)
        => ct.IsCancellationRequested ? ValueTask.FromCanceled<int>(ct) : ValueTask.FromResult(self.GeneratorFunc(self, output.Span));
    public delegate int GeneratorFuncDelegate(GeneratorStream self, Span<byte> output);
    public delegate ValueTask<int> GeneratorFuncAsyncDelegate(GeneratorStream self, Memory<byte> output, CancellationToken ct = default);
}