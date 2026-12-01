namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialEntityPersistInfoEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly ulong <spatialContext>k__BackingField; //Field offset: 0x10
	private readonly ulong <spatialEntityId>k__BackingField; //Field offset: 0x18

	public void* next
	{
		 get { } //Length: 8
	}

	public ulong spatialContext
	{
		 get { } //Length: 8
	}

	public ulong spatialEntityId
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialEntityPersistInfoEXT(void* next, ulong spatialContext, ulong spatialEntityId) { }

	public XrSpatialEntityPersistInfoEXT(ulong spatialContext, ulong spatialEntityId) { }

	public void* get_next() { }

	public ulong get_spatialContext() { }

	public ulong get_spatialEntityId() { }

	public XrStructureType get_type() { }

}

