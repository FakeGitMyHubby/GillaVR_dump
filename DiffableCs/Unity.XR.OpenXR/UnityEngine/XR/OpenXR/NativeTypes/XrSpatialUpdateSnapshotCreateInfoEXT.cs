namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialUpdateSnapshotCreateInfoEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <entityCount>k__BackingField; //Field offset: 0x10
	private readonly ulong* <entities>k__BackingField; //Field offset: 0x18
	private readonly uint <componentTypeCount>k__BackingField; //Field offset: 0x20
	private readonly XrSpatialComponentTypeEXT* <componentTypes>k__BackingField; //Field offset: 0x28
	private readonly ulong <baseSpace>k__BackingField; //Field offset: 0x30
	private readonly long <time>k__BackingField; //Field offset: 0x38

	public ulong baseSpace
	{
		 get { } //Length: 8
	}

	public uint componentTypeCount
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentTypeEXT* componentTypes
	{
		 get { } //Length: 8
	}

	public ulong* entities
	{
		 get { } //Length: 8
	}

	public uint entityCount
	{
		 get { } //Length: 8
	}

	public void* next
	{
		 get { } //Length: 8
	}

	public long time
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialUpdateSnapshotCreateInfoEXT(void* next, uint entityCount, ulong* entities, uint componentTypeCount, XrSpatialComponentTypeEXT* componentTypes, ulong baseSpace, long time) { }

	public XrSpatialUpdateSnapshotCreateInfoEXT(uint entityCount, ulong* entities, uint componentTypeCount, XrSpatialComponentTypeEXT* componentTypes, ulong baseSpace, long time) { }

	public ulong get_baseSpace() { }

	public uint get_componentTypeCount() { }

	public XrSpatialComponentTypeEXT* get_componentTypes() { }

	public ulong* get_entities() { }

	public uint get_entityCount() { }

	public void* get_next() { }

	public long get_time() { }

	public XrStructureType get_type() { }

}

