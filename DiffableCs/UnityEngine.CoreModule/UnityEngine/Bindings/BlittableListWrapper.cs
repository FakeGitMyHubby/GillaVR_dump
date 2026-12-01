namespace UnityEngine.Bindings;

internal struct BlittableListWrapper
{
	private MarshalledArray arrayWrapper; //Field offset: 0x0

	public BlittableListWrapper(BlittableArrayWrapper arrayWrapper, int listSize) { }

	internal void Unmarshal(List<TCollectionAccessor> list) { }

}

