namespace UnityEngine.Rendering.UnifiedRayTracing;

internal sealed class PersistentGpuArray`1 : IEnumerator<UxmlAsset>
{
	private BlockAllocator m_SlotAllocator; //Field offset: 0x0
	private ComputeBuffer m_GpuBuffer; //Field offset: 0x0
	private NativeArray<Tstruct> m_CpuList; //Field offset: 0x0
	private BitArray m_Updates; //Field offset: 0x0
	private bool m_gpuBufferDirty; //Field offset: 0x0
	private int m_ElementCount; //Field offset: 0x0

	public int elementCount
	{
		 get { } //Length: 8
	}

	public PersistentGpuArray`1(int initialSize) { }

	public Allocation Add(Tstruct element) { }

	public Allocation[] Add(int elementCount) { }

	public void Clear() { }

	public void Dispose() { }

	public Tstruct Get(Allocation allocation) { }

	public int get_elementCount() { }

	public ComputeBuffer GetGpuBuffer(CommandBuffer cmd) { }

	private void Grow() { }

	public void ModifyForEach(Func<Tstruct, Tstruct> lambda) { }

	public void Remove(Allocation allocation) { }

	public void Set(Allocation allocation, Tstruct element) { }

}

