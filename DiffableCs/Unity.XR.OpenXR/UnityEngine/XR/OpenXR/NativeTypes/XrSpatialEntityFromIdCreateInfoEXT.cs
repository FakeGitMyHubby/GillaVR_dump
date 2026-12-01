namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialEntityFromIdCreateInfoEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly ulong <entityId>k__BackingField; //Field offset: 0x10

	public ulong entityId
	{
		 get { } //Length: 8
	}

	public void* next
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialEntityFromIdCreateInfoEXT(void* next, ulong entityId) { }

	public XrSpatialEntityFromIdCreateInfoEXT(ulong entityId) { }

	public ulong get_entityId() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

