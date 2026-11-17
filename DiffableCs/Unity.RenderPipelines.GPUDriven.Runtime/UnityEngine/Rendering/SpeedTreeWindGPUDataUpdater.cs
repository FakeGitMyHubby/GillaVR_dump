namespace UnityEngine.Rendering;

internal class SpeedTreeWindGPUDataUpdater : IEnumerable<T>
{
	private InstanceDataSystem m_InstanceDataSystem; //Field offset: 0x10
	private InstanceCuller m_Culler; //Field offset: 0x18
	private ParallelBitArray m_ProcessedThisFrameTreeBits; //Field offset: 0x20
	private NativeArray<uint> m_CPUUploadBuffer; //Field offset: 0x40
	private GraphicsBuffer m_GPUUploadBuffer; //Field offset: 0x50

	public SpeedTreeWindGPUDataUpdater() { }

	public void Dispose() { }

	private void EnsureUploadBufferUintCount(int uintCount) { }

	public void Initialize(InstanceDataSystem instanceDataSystem, InstanceCuller culler) { }

	public void OnBeginContextRendering() { }

	public void UpdateGPUData() { }

	private void UpdateSpeedTreeWindAndUploadWindParamsToGPU(NativeArray<EntityId> treeRenderers, NativeArray<InstanceHandle> treeInstances, bool history) { }

}

