namespace System.Buffers;

public abstract class MemoryManager`1
{

	public abstract Span<T> GetSpan() { }

	public abstract MemoryHandle Pin(int elementIndex = null) { }

	protected internal virtual bool TryGetArray(out ArraySegment<T> segment) { }

}

