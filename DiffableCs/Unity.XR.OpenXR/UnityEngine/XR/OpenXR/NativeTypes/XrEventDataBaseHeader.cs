namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrEventDataBaseHeader
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8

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

	public XrEventDataBaseHeader(XrStructureType type, void* next) { }

	public XrEventDataBaseHeader(XrStructureType type) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

