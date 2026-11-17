namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentParentListEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <parentCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ulong* <parents>k__BackingField; //Field offset: 0x18

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint parentCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ulong* parents
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialComponentParentListEXT(void* next, uint parentCount, ulong* parents) { }

	public XrSpatialComponentParentListEXT(uint parentCount, ulong* parents) { }

	public XrSpatialComponentParentListEXT(void* next, NativeArray<ulong> parents) { }

	public XrSpatialComponentParentListEXT(NativeArray<ulong> parents) { }

	public XrSpatialComponentParentListEXT(void* next, ReadOnly<ulong> parents) { }

	public XrSpatialComponentParentListEXT(ReadOnly<ulong> parents) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public uint get_parentCount() { }

	[CompilerGenerated]
	public ulong* get_parents() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

