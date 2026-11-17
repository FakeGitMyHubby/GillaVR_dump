namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrBaseInStructure
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private void* <next>k__BackingField; //Field offset: 0x8

	public void* next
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

	public XrBaseInStructure(XrStructureType type, void* next) { }

	public XrBaseInStructure(XrStructureType type) { }

	[CompilerGenerated]
	[IsReadOnly]
	public void* get_next() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrStructureType get_type() { }

	[CompilerGenerated]
	public void set_next(void* value) { }

}

