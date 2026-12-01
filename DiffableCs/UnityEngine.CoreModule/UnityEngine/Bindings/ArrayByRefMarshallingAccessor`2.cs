namespace UnityEngine.Bindings;

internal struct ArrayByRefMarshallingAccessor`2 : KVPair<TKey, TValue>
{
	private T[] array; //Field offset: 0x0

	public ArrayByRefMarshallingAccessor`2(T[] array) { }

	public Span<T> AsSpan() { }

	public void CollectionChanged(int newSize) { }

	public T[] GetArray() { }

	public void SetEmpty() { }

	public void SetNull() { }

}

