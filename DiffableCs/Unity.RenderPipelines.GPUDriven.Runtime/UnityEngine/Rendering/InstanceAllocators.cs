namespace UnityEngine.Rendering;

internal struct InstanceAllocators
{
	private NativeHandleAllocator m_InstanceCPUHandleAllocator; //Field offset: 0x0
	private NativeArray<NativeHandleAllocator> m_InstanceGPUHandleAllocators; //Field offset: 0x48

	public InstanceHandle AllocateInstance() { }

	public InstanceGPUHandle AllocateInstanceGPUHandle(GPUArchetypeHandle archetype) { }

	public void Dispose() { }

	public void FreeInstance(InstanceHandle instance) { }

	public void FreeInstanceGPUHandle(InstanceGPUHandle gpuHandle) { }

	private NativeHandleAllocator GetInstanceGPUHandleAllocator(GPUArchetypeHandle archetype) { }

	public int GetInstanceGPUHandlesAllocatedCount(GPUArchetypeHandle archetype) { }

	public void Initialize() { }

	public int TrimGPUAllocatorLength(GPUArchetypeHandle archetype) { }

}

