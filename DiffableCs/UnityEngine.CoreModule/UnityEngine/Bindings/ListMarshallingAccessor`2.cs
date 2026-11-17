namespace UnityEngine.Bindings;

[DefaultMember("Item")]
[VisibleToOtherModules]
internal struct ListMarshallingAccessor`2 : AlignOfHelper<UnsafeList<GPUComponentDesc>>
{
	private List<TManagedElementType> list; //Field offset: 0x0
	private TMarshalledElementType[] array; //Field offset: 0x0

	public ListMarshallingAccessor`2(List<TManagedElementType> list) { }

	public Span<TMarshalledElementType> AsSpan() { }

	public void CollectionChanged(int newSize) { }

	public void SetEmpty() { }

	public void SetNull() { }

}

