namespace UnityEngine.Rendering;

internal struct GPUArchetypeManager : List<LensFlareCompInfo>
{
	public const int kMaxComponentsCount = null; //Field offset: 0x0
	public const int kGPUArchetypeBits = null; //Field offset: 0x0
	public const int kMaxGPUArchetypesCount = null; //Field offset: 0x0
	public const int kGPUArchetypeBitsMask = null; //Field offset: 0x0
	private NativeHandleAllocator m_ComponentHandleAllocator; //Field offset: 0x0
	private NativeHandleAllocator m_ArchetypeHandleAllocator; //Field offset: 0x48
	private NativeList<GPUComponentDesc> m_Components; //Field offset: 0x90
	private NativeList<GPUArchetypeDesc> m_Archetypes; //Field offset: 0x98
	private NativeParallelHashMap<int, GPUComponentHandle> m_ComponentHash; //Field offset: 0xA0
	private NativeParallelHashMap<GPUComponentSet, GPUArchetypeHandle> m_ArchetypeHash; //Field offset: 0xB0
	private NativeParallelHashMap<GPUArchetypeHandle, GPUComponentSet> m_ComponentSetHash; //Field offset: 0xC0
	private GraphicsDeviceType m_GraphicsDeviceType; //Field offset: 0xD0

	public GPUArchetypeHandle CreateArchetype(GPUComponentSet componentSet) { }

	public GPUComponentHandle CreateComponent(int propertyID, int byteSize, bool isPerInstance) { }

	public GPUComponentHandle CreateComponent(int propertyID, bool isPerInstance) { }

	public void Dispose() { }

	public GPUArchetypeHandle FindArchetype(GPUComponentSet componentSet) { }

	public GPUComponentHandle FindComponent(int propertyID) { }

	public GPUComponentSet FindComponentSet(GPUArchetypeHandle archetype) { }

	public GPUArchetypeDesc GetArchetypeDesc(GPUArchetypeHandle archetypeHandle) { }

	public int GetArchetypesCount() { }

	public GPUComponentDesc GetComponentDesc(GPUComponentHandle componentHandle) { }

	public int GetComponentsCount() { }

	public GPUArchetypeHandle GetOrCreateArchetype(GPUComponentSet componentSet) { }

	public GPUComponentHandle GetOrCreateComponent(int propertyID, int byteSize, bool perInstance) { }

	public void Initialize() { }

}

