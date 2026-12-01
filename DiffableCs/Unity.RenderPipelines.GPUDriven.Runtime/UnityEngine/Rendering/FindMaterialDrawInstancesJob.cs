namespace UnityEngine.Rendering;

internal struct FindMaterialDrawInstancesJob : T
{
	public const int k_MaxBatchSize = null; //Field offset: 0x0
	public NativeArray<uint> materialsSorted; //Field offset: 0x0
	public NativeList<DrawInstance> drawInstances; //Field offset: 0x10
	public ParallelWriter<int> outDrawInstanceIndicesWriter; //Field offset: 0x18

	public void Execute(int startIndex, int count) { }

}

