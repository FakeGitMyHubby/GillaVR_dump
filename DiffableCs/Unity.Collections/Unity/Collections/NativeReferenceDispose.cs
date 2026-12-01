namespace Unity.Collections;

internal struct NativeReferenceDispose
{
	internal void* m_Data; //Field offset: 0x0
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x8

	public void Dispose() { }

}

