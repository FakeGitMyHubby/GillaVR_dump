namespace UnityEngine.Rendering.UnifiedRayTracing;

internal sealed class HardwareRayTracingAccelStruct : T, PlayFabRequestEvent<DeleteInventoryCollectionRequest>
{
	private readonly RayTracingAccelerationStructure <accelStruct>k__BackingField; //Field offset: 0x10
	private readonly RayTracingAccelerationStructureBuildFlags m_BuildFlags; //Field offset: 0x18
	private readonly Dictionary<int, Mesh> m_Meshes; //Field offset: 0x20
	private readonly ReferenceCounter m_Counter; //Field offset: 0x28

	public RayTracingAccelerationStructure accelStruct
	{
		 get { } //Length: 8
	}

	internal HardwareRayTracingAccelStruct(AccelerationStructureOptions options, ReferenceCounter counter) { }

	public int AddInstance(MeshInstanceDesc meshInstance) { }

	public void Build(CommandBuffer cmd, GraphicsBuffer scratchBuffer) { }

	private void CheckInstanceHandleIsValid(int instanceHandle) { }

	public void ClearInstances() { }

	public void Dispose() { }

	public RayTracingAccelerationStructure get_accelStruct() { }

	public ulong GetBuildScratchBufferRequiredSizeInBytes() { }

	public void RemoveInstance(int instanceHandle) { }

	public void UpdateInstanceID(int instanceHandle, uint instanceID) { }

	public void UpdateInstanceMask(int instanceHandle, uint mask) { }

	public void UpdateInstanceTransform(int instanceHandle, Matrix4x4 localToWorldMatrix) { }

}

