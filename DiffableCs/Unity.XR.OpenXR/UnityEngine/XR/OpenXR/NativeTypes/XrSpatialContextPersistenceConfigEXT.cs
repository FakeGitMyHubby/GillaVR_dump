namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialContextPersistenceConfigEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <persistenceContextCount>k__BackingField; //Field offset: 0x10
	private readonly ulong* <persistenceContexts>k__BackingField; //Field offset: 0x18

	public void* next
	{
		 get { } //Length: 8
	}

	public uint persistenceContextCount
	{
		 get { } //Length: 8
	}

	public ulong* persistenceContexts
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialContextPersistenceConfigEXT(void* next, uint persistenceContextCount, ulong* persistenceContexts) { }

	public XrSpatialContextPersistenceConfigEXT(uint persistenceContextCount, ulong* persistenceContexts) { }

	public XrSpatialContextPersistenceConfigEXT(void* next, NativeArray<ulong> persistenceContexts) { }

	public XrSpatialContextPersistenceConfigEXT(NativeArray<ulong> persistenceContexts) { }

	public XrSpatialContextPersistenceConfigEXT(void* next, ReadOnly<ulong> persistenceContexts) { }

	public XrSpatialContextPersistenceConfigEXT(ReadOnly<ulong> persistenceContexts) { }

	public void* get_next() { }

	public uint get_persistenceContextCount() { }

	public ulong* get_persistenceContexts() { }

	public XrStructureType get_type() { }

}

