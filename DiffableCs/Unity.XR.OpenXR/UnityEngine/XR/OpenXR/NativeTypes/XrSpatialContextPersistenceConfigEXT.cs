namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialContextPersistenceConfigEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <persistenceContextCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ulong* <persistenceContexts>k__BackingField; //Field offset: 0x18

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint persistenceContextCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ulong* persistenceContexts
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialContextPersistenceConfigEXT(void* next, uint persistenceContextCount, ulong* persistenceContexts) { }

	public XrSpatialContextPersistenceConfigEXT(uint persistenceContextCount, ulong* persistenceContexts) { }

	public XrSpatialContextPersistenceConfigEXT(void* next, NativeArray<ulong> persistenceContexts) { }

	public XrSpatialContextPersistenceConfigEXT(NativeArray<ulong> persistenceContexts) { }

	public XrSpatialContextPersistenceConfigEXT(void* next, ReadOnly<ulong> persistenceContexts) { }

	public XrSpatialContextPersistenceConfigEXT(ReadOnly<ulong> persistenceContexts) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public uint get_persistenceContextCount() { }

	[CompilerGenerated]
	public ulong* get_persistenceContexts() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

