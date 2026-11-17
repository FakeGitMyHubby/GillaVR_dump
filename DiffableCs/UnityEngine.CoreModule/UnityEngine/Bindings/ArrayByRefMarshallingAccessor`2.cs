namespace UnityEngine.Bindings;

[DefaultMember("Item")]
[VisibleToOtherModules]
internal struct ArrayByRefMarshallingAccessor`2 : T
{
	private TMarshalledElementType[] array; //Field offset: 0x0

	public ArrayByRefMarshallingAccessor`2(TManagedElementType[] array) { }

	public Span<TMarshalledElementType> AsSpan() { }

	public void CollectionChanged(int newSize) { }

	public TManagedElementType[] GetArray() { }

	public void SetEmpty() { }

	public void SetNull() { }

}

