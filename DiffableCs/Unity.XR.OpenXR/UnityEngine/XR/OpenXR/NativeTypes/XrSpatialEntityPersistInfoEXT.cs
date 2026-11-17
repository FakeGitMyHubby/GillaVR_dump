namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialEntityPersistInfoEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ulong <spatialContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ulong <spatialEntityId>k__BackingField; //Field offset: 0x18

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ulong spatialContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ulong spatialEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialEntityPersistInfoEXT(void* next, ulong spatialContext, ulong spatialEntityId) { }

	public XrSpatialEntityPersistInfoEXT(ulong spatialContext, ulong spatialEntityId) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public ulong get_spatialContext() { }

	[CompilerGenerated]
	public ulong get_spatialEntityId() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

