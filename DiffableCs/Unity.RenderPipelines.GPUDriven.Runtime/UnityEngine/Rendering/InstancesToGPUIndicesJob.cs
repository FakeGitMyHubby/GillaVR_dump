namespace UnityEngine.Rendering;

internal struct InstancesToGPUIndicesJob : T
{
	public RenderWorld renderWorld; //Field offset: 0x0
	public NativeArray<int> instancesCountPrefixSum; //Field offset: 0x1D0
	public GPUInstanceDataBufferLayout layout; //Field offset: 0x1E0
	public NativeArray<InstanceHandle> instances; //Field offset: 0x1F8
	public NativeArray<GPUInstanceIndex> gpuIndices; //Field offset: 0x208

	public void Execute(int index) { }

}

