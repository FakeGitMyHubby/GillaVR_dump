namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialBufferGetInfoEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly ulong <bufferId>k__BackingField; //Field offset: 0x10

	public ulong bufferId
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

	public XrSpatialBufferGetInfoEXT(void* next, ulong bufferId) { }

	public XrSpatialBufferGetInfoEXT(ulong bufferId) { }

	public ulong get_bufferId() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

