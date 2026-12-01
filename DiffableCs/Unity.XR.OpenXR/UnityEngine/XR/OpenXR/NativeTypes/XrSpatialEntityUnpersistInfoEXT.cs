namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialEntityUnpersistInfoEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly XrUuid <persistUuid>k__BackingField; //Field offset: 0x10

	public void* next
	{
		 get { } //Length: 8
	}

	public XrUuid persistUuid
	{
		 get { } //Length: 12
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialEntityUnpersistInfoEXT(void* next, XrUuid persistUuid) { }

	public XrSpatialEntityUnpersistInfoEXT(XrUuid persistUuid) { }

	public void* get_next() { }

	public XrUuid get_persistUuid() { }

	public XrStructureType get_type() { }

}

