namespace UnityEngine.Bindings;

internal interface ICollectionMarshallingAccessor`1
{

	public Span<T3> AsSpan() { }

	public void CollectionChanged(int newSize) { }

	public void SetEmpty() { }

	public void SetNull() { }

}

