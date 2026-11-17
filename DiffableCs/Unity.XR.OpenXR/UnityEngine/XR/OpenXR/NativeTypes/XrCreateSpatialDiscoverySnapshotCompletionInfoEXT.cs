namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrCreateSpatialDiscoverySnapshotCompletionInfoEXT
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
	private readonly ulong <future>k__BackingField; //Field offset: 0x20

	public ulong baseSpace
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ulong future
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

	public XrCreateSpatialDiscoverySnapshotCompletionInfoEXT(void* next, ulong baseSpace, long time, ulong future) { }

	public XrCreateSpatialDiscoverySnapshotCompletionInfoEXT(ulong baseSpace, long time, ulong future) { }

	[CompilerGenerated]
	public ulong get_baseSpace() { }

	[CompilerGenerated]
	public ulong get_future() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public long get_time() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

