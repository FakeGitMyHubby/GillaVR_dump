namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrFutureCancelInfoEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ulong <future>k__BackingField; //Field offset: 0x10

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

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrFutureCancelInfoEXT(void* next, ulong future) { }

	public XrFutureCancelInfoEXT(ulong future) { }

	[CompilerGenerated]
	public ulong get_future() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

