namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialUpdateSnapshotCreateInfoEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <entityCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ulong* <entities>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly uint <componentTypeCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly XrSpatialComponentTypeEXT* <componentTypes>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ulong <baseSpace>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <time>k__BackingField; //Field offset: 0x38

	public ulong baseSpace
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint componentTypeCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialComponentTypeEXT* componentTypes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ulong* entities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint entityCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long time
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialUpdateSnapshotCreateInfoEXT(void* next, uint entityCount, ulong* entities, uint componentTypeCount, XrSpatialComponentTypeEXT* componentTypes, ulong baseSpace, long time) { }

	public XrSpatialUpdateSnapshotCreateInfoEXT(uint entityCount, ulong* entities, uint componentTypeCount, XrSpatialComponentTypeEXT* componentTypes, ulong baseSpace, long time) { }

	[CompilerGenerated]
	public ulong get_baseSpace() { }

	[CompilerGenerated]
	public uint get_componentTypeCount() { }

	[CompilerGenerated]
	public XrSpatialComponentTypeEXT* get_componentTypes() { }

	[CompilerGenerated]
	public ulong* get_entities() { }

	[CompilerGenerated]
	public uint get_entityCount() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public long get_time() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

