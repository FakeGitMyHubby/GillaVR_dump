namespace UnityEngine.UIElements.Layout;

internal class ManagedObjectStore`1
{
	private readonly int m_ChunkSize; //Field offset: 0x0
	private int m_Length; //Field offset: 0x0
	private readonly List<T[]> m_Chunks; //Field offset: 0x0
	private readonly Queue<int> m_Free; //Field offset: 0x0

	public ManagedObjectStore`1(int chunkSize = null) { }

	public T GetValue(int index) { }

	public void UpdateValue(ref int index, T value) { }

}

