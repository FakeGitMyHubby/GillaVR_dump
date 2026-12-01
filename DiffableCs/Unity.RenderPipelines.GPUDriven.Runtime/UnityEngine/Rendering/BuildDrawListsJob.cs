namespace UnityEngine.Rendering;

internal struct BuildDrawListsJob : T
{
	public const int k_IntsPerCacheLine = null; //Field offset: 0x0
	public NativeParallelHashMap<DrawKey, int> batchHash; //Field offset: 0x0
	public NativeList<DrawInstance> drawInstances; //Field offset: 0x10
	public NativeList<DrawBatch> drawBatches; //Field offset: 0x18
	public NativeArray<int> internalDrawIndex; //Field offset: 0x20
	public NativeArray<int> drawInstanceIndices; //Field offset: 0x30

	public void Execute(int index) { }

	private static int IncrementCounter(int* counter) { }

}

