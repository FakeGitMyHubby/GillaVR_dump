namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct InstancesToGPUIndicesJob : IEnumerable<TSource>
{
	[ReadOnly]
	public RenderWorld renderWorld; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<int> instancesCountPrefixSum; //Field offset: 0x1D0
	[ReadOnly]
	public GPUInstanceDataBufferLayout layout; //Field offset: 0x1E0
	[ReadOnly]
	public NativeArray<InstanceHandle> instances; //Field offset: 0x1F8
	[WriteOnly]
	public NativeArray<GPUInstanceIndex> gpuIndices; //Field offset: 0x208

	public void Execute(int index) { }

}

