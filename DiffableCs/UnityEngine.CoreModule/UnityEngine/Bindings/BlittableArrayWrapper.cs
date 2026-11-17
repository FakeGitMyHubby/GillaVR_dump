namespace UnityEngine.Bindings;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[VisibleToOtherModules]
internal struct BlittableArrayWrapper
{
	internal MarshalledArray arrayWrapper; //Field offset: 0x0

	public BlittableArrayWrapper(void* data, int size) { }

	internal void Unmarshal(ref T[] array) { }

}

