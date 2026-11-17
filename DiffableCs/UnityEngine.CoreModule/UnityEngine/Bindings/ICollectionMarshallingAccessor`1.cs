namespace UnityEngine.Bindings;

[DefaultMember("Item")]
[VisibleToOtherModules]
internal interface ICollectionMarshallingAccessor`1
{

	public Span<T> AsSpan() { }

	public void CollectionChanged(int newSize) { }

	public void SetEmpty() { }

	public void SetNull() { }

}

