namespace UnityEngine.Rendering;

internal struct GPUInstanceUploadData : List<AllocToUpdate>
{
	private NativeArray<GPUComponentHandle> m_Components; //Field offset: 0x0
	private NativeArray<int> m_ComponentGPUAddress; //Field offset: 0x10
	private NativeArray<int> m_ComponentSize; //Field offset: 0x20
	private NativeArray<bool> m_ComponentPerInstance; //Field offset: 0x30
	private NativeArray<int> m_ComponentIndices; //Field offset: 0x40
	private NativeList<GPUComponentHandle> m_WrittenComponents; //Field offset: 0x50
	private int m_Length; //Field offset: 0x58
	private int m_UploadDataUIntSize; //Field offset: 0x5C

	public ReadOnly<int> componentGPUAddress
	{
		 get { } //Length: 72
	}

	public int length
	{
		 get { } //Length: 8
	}

	public int uploadDataUIntSize
	{
		 get { } //Length: 8
	}

	public ReadOnly<GPUComponentHandle> writtenComponents
	{
		 get { } //Length: 72
	}

	public GPUInstanceUploadData(ref GPUArchetypeManager archetypeManager, NativeArray<GPUComponentHandle> components, int length, Allocator allocator) { }

	public void Dispose() { }

	public int FindComponentIndex(GPUComponentHandle component) { }

	public ReadOnly<int> get_componentGPUAddress() { }

	public int get_length() { }

	public int get_uploadDataUIntSize() { }

	public ReadOnly<GPUComponentHandle> get_writtenComponents() { }

	public int PrepareComponentWrite(GPUComponentHandle component) { }

	public JobHandle ScheduleWriteComponentsJob(NativeArray<T> instanceData, GPUComponentHandle component, NativeArray<uint> uploadBuffer) { }

	public JobHandle ScheduleWriteComponentsJob(JaggedSpan<byte> instanceData, GPUComponentHandle component, int componentSize, NativeArray<uint> uploadBuffer) { }

}

