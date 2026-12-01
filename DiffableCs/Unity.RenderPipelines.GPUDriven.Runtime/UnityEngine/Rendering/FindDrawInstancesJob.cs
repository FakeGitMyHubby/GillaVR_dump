namespace UnityEngine.Rendering;

internal struct FindDrawInstancesJob : List<CreatorPropertyContext>
{
	public const int k_MaxBatchSize = null; //Field offset: 0x0
	public NativeArray<InstanceHandle> instancesSorted; //Field offset: 0x0
	public NativeList<DrawInstance> drawInstances; //Field offset: 0x10
	public ParallelWriter<int> outDrawInstanceIndicesWriter; //Field offset: 0x18

	public void Execute(int startIndex, int count) { }

}

