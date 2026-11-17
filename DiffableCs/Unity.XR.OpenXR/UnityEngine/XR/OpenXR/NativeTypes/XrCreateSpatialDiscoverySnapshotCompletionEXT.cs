namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrCreateSpatialDiscoverySnapshotCompletionEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private XrResult <futureResult>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <snapshot>k__BackingField; //Field offset: 0x18

	public static XrCreateSpatialDiscoverySnapshotCompletionEXT defaultValue
	{
		 get { } //Length: 36
	}

	public XrResult futureResult
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public void* next
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ulong snapshot
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public XrCreateSpatialDiscoverySnapshotCompletionEXT(void* next, XrResult futureResult, ulong snapshot) { }

	public XrCreateSpatialDiscoverySnapshotCompletionEXT(XrResult futureResult, ulong snapshot) { }

	public static XrCreateSpatialDiscoverySnapshotCompletionEXT get_defaultValue() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrResult get_futureResult() { }

	[CompilerGenerated]
	[IsReadOnly]
	public void* get_next() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_snapshot() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrStructureType get_type() { }

	[CompilerGenerated]
	public void set_futureResult(XrResult value) { }

	[CompilerGenerated]
	public void set_next(void* value) { }

	[CompilerGenerated]
	public void set_snapshot(ulong value) { }

}

