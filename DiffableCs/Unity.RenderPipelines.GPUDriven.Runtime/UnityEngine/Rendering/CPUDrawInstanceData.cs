namespace UnityEngine.Rendering;

internal class CPUDrawInstanceData
{
	private NativeParallelHashMap<RangeKey, int> m_RangeHash; //Field offset: 0x10
	private NativeList<DrawRange> m_DrawRanges; //Field offset: 0x20
	private NativeParallelHashMap<DrawKey, int> m_BatchHash; //Field offset: 0x28
	private NativeList<DrawBatch> m_DrawBatches; //Field offset: 0x38
	private NativeList<DrawInstance> m_DrawInstances; //Field offset: 0x40
	private NativeList<int> m_DrawInstanceIndices; //Field offset: 0x48
	private NativeList<int> m_DrawBatchIndices; //Field offset: 0x50
	private bool m_NeedsRebuild; //Field offset: 0x58

	public NativeParallelHashMap<DrawKey, int> batchHash
	{
		 get { } //Length: 12
	}

	public NativeList<DrawBatch> drawBatches
	{
		 get { } //Length: 8
	}

	public NativeArray<int> drawBatchIndices
	{
		 get { } //Length: 72
	}

	public NativeArray<int> drawInstanceIndices
	{
		 get { } //Length: 72
	}

	public NativeList<DrawInstance> drawInstances
	{
		 get { } //Length: 8
	}

	public NativeList<DrawRange> drawRanges
	{
		 get { } //Length: 8
	}

	public NativeParallelHashMap<RangeKey, int> rangeHash
	{
		 get { } //Length: 12
	}

	public bool valid
	{
		 get { } //Length: 68
	}

	public CPUDrawInstanceData() { }

	public void DestroyDrawInstanceIndices(NativeArray<int> drawInstanceIndicesToDestroy) { }

	public void DestroyDrawInstances(NativeArray<InstanceHandle> destroyedInstances) { }

	public void DestroyMaterialDrawInstances(NativeArray<uint> destroyedBatchMaterials) { }

	public void Dispose() { }

	public NativeParallelHashMap<DrawKey, int> get_batchHash() { }

	public NativeList<DrawBatch> get_drawBatches() { }

	public NativeArray<int> get_drawBatchIndices() { }

	public NativeArray<int> get_drawInstanceIndices() { }

	public NativeList<DrawInstance> get_drawInstances() { }

	public NativeList<DrawRange> get_drawRanges() { }

	public NativeParallelHashMap<RangeKey, int> get_rangeHash() { }

	public bool get_valid() { }

	public void Initialize() { }

	public void NeedsRebuild() { }

	public void RebuildDrawListsIfNeeded() { }

}

