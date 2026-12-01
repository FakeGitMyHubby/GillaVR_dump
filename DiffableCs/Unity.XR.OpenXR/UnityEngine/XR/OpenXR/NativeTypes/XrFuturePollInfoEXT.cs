namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrFuturePollInfoEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly ulong <future>k__BackingField; //Field offset: 0x10

	public ulong future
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

	public XrFuturePollInfoEXT(void* next, ulong future) { }

	public XrFuturePollInfoEXT(ulong future) { }

	public ulong get_future() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

