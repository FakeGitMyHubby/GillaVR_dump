namespace UnityEngine.Rendering.UnifiedRayTracing;

public interface IRayTracingAccelStruct : IEnumerator<Parameter>
{

	public int AddInstance(MeshInstanceDesc meshInstance) { }

	public void Build(CommandBuffer cmd, GraphicsBuffer scratchBuffer) { }

	public void ClearInstances() { }

	public ulong GetBuildScratchBufferRequiredSizeInBytes() { }

	public void RemoveInstance(int instanceHandle) { }

	public void UpdateInstanceID(int instanceHandle, uint instanceID) { }

	public void UpdateInstanceMask(int instanceHandle, uint mask) { }

	public void UpdateInstanceTransform(int instanceHandle, Matrix4x4 localToWorldMatrix) { }

}

