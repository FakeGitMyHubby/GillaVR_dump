namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialAnchorCreateInfoEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly ulong <baseSpace>k__BackingField; //Field offset: 0x10
	private readonly long <time>k__BackingField; //Field offset: 0x18
	private readonly XrPosef <pose>k__BackingField; //Field offset: 0x20

	public ulong baseSpace
	{
		 get { } //Length: 8
	}

	public void* next
	{
		 get { } //Length: 8
	}

	public XrPosef pose
	{
		 get { } //Length: 20
	}

	public long time
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialAnchorCreateInfoEXT(void* next, ulong baseSpace, long time, XrPosef pose) { }

	public XrSpatialAnchorCreateInfoEXT(ulong baseSpace, long time, XrPosef pose) { }

	public XrSpatialAnchorCreateInfoEXT(void* next, ulong baseSpace, long time, Vector3 position, Quaternion rotation) { }

	public XrSpatialAnchorCreateInfoEXT(ulong baseSpace, long time, Vector3 position, Quaternion rotation) { }

	public ulong get_baseSpace() { }

	public void* get_next() { }

	public XrPosef get_pose() { }

	public long get_time() { }

	public XrStructureType get_type() { }

}

