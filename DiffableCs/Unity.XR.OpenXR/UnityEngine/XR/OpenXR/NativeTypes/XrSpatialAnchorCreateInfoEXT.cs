namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialAnchorCreateInfoEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ulong <baseSpace>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <time>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly XrPosef <pose>k__BackingField; //Field offset: 0x20

	public ulong baseSpace
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrPosef pose
	{
		[CompilerGenerated]
		 get { } //Length: 20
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

	public XrSpatialAnchorCreateInfoEXT(void* next, ulong baseSpace, long time, XrPosef pose) { }

	public XrSpatialAnchorCreateInfoEXT(ulong baseSpace, long time, XrPosef pose) { }

	public XrSpatialAnchorCreateInfoEXT(void* next, ulong baseSpace, long time, Vector3 position, Quaternion rotation) { }

	public XrSpatialAnchorCreateInfoEXT(ulong baseSpace, long time, Vector3 position, Quaternion rotation) { }

	[CompilerGenerated]
	public ulong get_baseSpace() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrPosef get_pose() { }

	[CompilerGenerated]
	public long get_time() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

