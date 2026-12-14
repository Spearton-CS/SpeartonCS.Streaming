# SpeartonCS.Streaming

[![GitHub](https://img.shields.io/badge/GitHub-SpeartonCS.Streaming-181717?logo=github)](https://github.com/Spearton-CS/SpeartonCS.Streaming)
[![NuGet](https://img.shields.io/nuget/v/SpeartonCS.Streaming?logo=nuget&label=NuGet)](https://www.nuget.org/packages/SpeartonCS.Streaming)

A family of `Stream` implementations for .NET: compose several streams, wrap a single one, or generate endless data.

```shell
dotnet add package SpeartonCS.Streaming
```

## Requirements

| Target | Support |
| --- | --- |
| .NET 8 – .NET 11 | **Recommended** |
| .NET 6 | Minimum supported version |

The root namespace is `SpeartonCS.Streaming`.

## Project status

> **First release.** The library is usable, but not yet very stable. The available streams have only been checked with basic manual tests, and there are **no unit tests yet**. Verify the behavior for your scenario before relying on it in production.

Types marked with ⚠️ may change significantly in future versions, including breaking changes.

## Core concepts

### ModernStream

`ModernStream` is the base `Stream` class of this library. The streams in this package derive from it, directly or through intermediate base classes.

- It handles the common `Stream` boilerplate.
- It reduces what a derived class has to override to `Span<byte>` / `Memory<byte>` based reads and writes, plus the stream properties.
- It adds extra read and write APIs that work with other `Stream` instances.

For any other `Stream`, the same read and write APIs are available through `StreamExtensions`.

## Available streams

Each section title is a namespace.

### SpeartonCS.Streaming.Compositing

Abstractions over **multiple** streams.

| Type | Description |
| --- | --- |
| `CompositingStream` | Base class for all compositing streams. |

### SpeartonCS.Streaming.Compositing.Directional

| Type | Description |
| --- | --- |
| `TwoWayStream` | Reads from the `Input` stream and writes to the `Output` stream. |

### SpeartonCS.Streaming.Compositing.Mirrored

| Type | Description |
| --- | --- |
| `BackupingStream` ⚠️ | Reading takes data from `Source` and also writes it to `Backup`. Writing sends data to both `Source` and `Backup`. |
| `ParallelStream` ⚠️ | Parallelism is configurable separately for reads and writes. With parallel reading disabled, only the first readable stream is read. With parallel writing disabled, only the first writable stream is written to. |

### SpeartonCS.Streaming.Infinite

Endless data sources.

| Type | Description |
| --- | --- |
| `IInfiniteStream<TSelf>` | Marker interface for generic constraints. It declares no usable members and only requires `TSelf` to be a `Stream`. |

> **Note:** an infinite stream has no natural end. Do not copy it or read it "to the end" without your own limit or cancellation.

All streams in the two namespaces below are **non-seekable** and **non-writable**.

### SpeartonCS.Streaming.Infinite.Dynamic

| Type | Description |
| --- | --- |
| `GeneratorStream` | Produces data using your function. Asynchronous functions are supported. |
| `RandomStream` | Produces random bytes using `Random.Shared`. Not suitable for cryptography. |

### SpeartonCS.Streaming.Infinite.Fixed

| Type | Description |
| --- | --- |
| `PatternStream` | Repeats a `ReadOnlyMemory<byte>` pattern cyclically. |
| `ZeroStream` | Returns only zero bytes. |
| `FillStream` | Returns only the byte specified by `FillByte`. |

### SpeartonCS.Streaming.Wrapping

Abstractions over a **single** underlying stream.

| Type | Description |
| --- | --- |
| `WrappingStream` ⚠️ | Base class for all wrapping streams. By default, it forwards most operations to the underlying stream. |
| `IWrappingStream` ⚠️ | Companion to `WrappingStream` that provides `static abstract` members as a convenience for generic code. These members are required only on .NET 7 and later. |

### SpeartonCS.Streaming.Wrapping.Handling

| Type | Description |
| --- | --- |
| `CountingStream` | Counts the bytes read from and written to the underlying stream. |
| `HashingStream` ⚠️ | Base class for streams that compute a hash while data is read from or written to the underlying stream. |
| `LazyStream` | Calls your factory function on the first operation that needs the underlying stream. Asynchronous factories are supported. |
| `LeaveOpenStream` | Forwards all operations to the underlying stream, except closing: the underlying stream is always left open. |

### SpeartonCS.Streaming.Wrapping.Mutating

| Type | Description |
| --- | --- |
| `PrefixStream` ⚠️ | Base class for streams that add a prefix to the underlying stream. |
| `PostfixStream` ⚠️ | Base class for streams that add a postfix to the underlying stream. |
| `PrePostfixStream` ⚠️ | Combines prefix and postfix behavior. It does not inherit from `PrefixStream` or `PostfixStream`. |
| `TransformStream` ⚠️ | Base class for streams that transform data read from or written to the underlying stream. |

## Planned

The following types are **not available yet**. Their design may change before release.

| Type | Namespace | Description |
| --- | --- | --- |
| `FragmentedMemoryStream` | `Compositing.Sequential.Memory` | A non-expandable stream over multiple `Memory<byte>` or `ReadOnlyMemory<byte>` fragments. |
| `FragmentedStream` | `Compositing.Sequential` | A stream made of multiple `Stream` fragments. Intended to be non-expandable, but this is not guaranteed. |
| `SpillStream` | `Compositing.Sequential` | Two streams used in sequence: one before the "spill" point and one after it. Example: a `MemoryStream` that spills into a `FileStream` after 1 GB. |
| `SubStream` | `Wrapping.Handling` | A slice of the underlying stream. |

---

# For further plans, see `TODO.md` and `FutureStreams.md` in the project repository.