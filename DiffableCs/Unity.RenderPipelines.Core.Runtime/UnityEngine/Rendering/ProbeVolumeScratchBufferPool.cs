namespace UnityEngine.Rendering;

internal class ProbeVolumeScratchBufferPool
{
	private struct ObsoleteSerializablePerScenarioDataItem
	{
		public string scenario; //Field offset: 0x0
		public ObsoletePerScenarioData data; //Field offset: 0x8

	}

	private class ScratchBufferPool : T
	{
		public int chunkCount; //Field offset: 0x10
		public Stack<CellStreamingScratchBuffer> pool; //Field offset: 0x18

		public ScratchBufferPool(int chunkCount) { }

		private ScratchBufferPool() { }

		public int CompareTo(ScratchBufferPool other) { }

	}

	private static int s_ChunkCount; //Field offset: 0x0
	private int <chunkSize>k__BackingField; //Field offset: 0x10
	private int <maxChunkCount>k__BackingField; //Field offset: 0x14
	private int m_L0Size; //Field offset: 0x18
	private int m_L1Size; //Field offset: 0x1C
	private int m_ValiditySize; //Field offset: 0x20
	private int m_ValidityLayerCount; //Field offset: 0x24
	private int m_L2Size; //Field offset: 0x28
	private int m_ProbeOcclusionSize; //Field offset: 0x2C
	private int m_SkyOcclusionSize; //Field offset: 0x30
	private int m_SkyShadingDirectionSize; //Field offset: 0x34
	private int m_CurrentlyAllocatedChunkCount; //Field offset: 0x38
	private List<ScratchBufferPool> m_Pools; //Field offset: 0x40
	private Dictionary<int, CellStreamingScratchBufferLayout> m_Layouts; //Field offset: 0x48

	public int allocatedMemory
	{
		 get { } //Length: 16
	}

	public int chunkSize
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int maxChunkCount
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public ProbeVolumeScratchBufferPool(ProbeVolumeBakingSet bakingSet, ProbeVolumeSHBands shBands) { }

	public bool AllocateScratchBuffer(int chunkCount, out CellStreamingScratchBuffer scratchBuffer, out CellStreamingScratchBufferLayout layout, bool allocateGraphicsBuffers) { }

	public void Cleanup() { }

	private CellStreamingScratchBuffer CreateScratchBuffer(int chunkCount, bool allocateGraphicsBuffers) { }

	public int get_allocatedMemory() { }

	public int get_chunkSize() { }

	public int get_maxChunkCount() { }

	private CellStreamingScratchBufferLayout GetOrCreateScratchBufferLayout(int chunkCount) { }

	public void ReleaseScratchBuffer(CellStreamingScratchBuffer scratchBuffer) { }

	private void set_chunkSize(int value) { }

	private void set_maxChunkCount(int value) { }

}

