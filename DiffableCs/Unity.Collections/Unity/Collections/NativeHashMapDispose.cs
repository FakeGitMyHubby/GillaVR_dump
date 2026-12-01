namespace Unity.Collections;

internal struct NativeHashMapDispose
{
	internal UnsafeHashMap<int, int>* m_HashMapData; //Field offset: 0x0
	internal AllocatorHandle m_Allocator; //Field offset: 0x8

	internal void Dispose() { }

}

