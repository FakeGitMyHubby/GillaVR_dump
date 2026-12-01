namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrEventDataBaseHeader
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8

	public void* next
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrEventDataBaseHeader(XrStructureType type, void* next) { }

	public XrEventDataBaseHeader(XrStructureType type) { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

