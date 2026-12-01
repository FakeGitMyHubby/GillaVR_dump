namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrBaseInStructure
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private void* <next>k__BackingField; //Field offset: 0x8

	public void* next
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrBaseInStructure(XrStructureType type, void* next) { }

	public XrBaseInStructure(XrStructureType type) { }

	public void* get_next() { }

	public XrStructureType get_type() { }

	public void set_next(void* value) { }

}

