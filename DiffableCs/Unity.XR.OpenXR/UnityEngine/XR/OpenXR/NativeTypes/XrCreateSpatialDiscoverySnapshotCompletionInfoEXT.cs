namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrCreateSpatialDiscoverySnapshotCompletionInfoEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly ulong <baseSpace>k__BackingField; //Field offset: 0x10
	private readonly long <time>k__BackingField; //Field offset: 0x18
	private readonly ulong <future>k__BackingField; //Field offset: 0x20

	public ulong baseSpace
	{
		 get { } //Length: 8
	}

	public ulong future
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

	public XrCreateSpatialDiscoverySnapshotCompletionInfoEXT(void* next, ulong baseSpace, long time, ulong future) { }

	public XrCreateSpatialDiscoverySnapshotCompletionInfoEXT(ulong baseSpace, long time, ulong future) { }

	public ulong get_baseSpace() { }

	public ulong get_future() { }

	public void* get_next() { }

	public long get_time() { }

	public XrStructureType get_type() { }

}

