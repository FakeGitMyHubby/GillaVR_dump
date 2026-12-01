namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentParentListEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <parentCount>k__BackingField; //Field offset: 0x10
	private readonly ulong* <parents>k__BackingField; //Field offset: 0x18

	public void* next
	{
		 get { } //Length: 8
	}

	public uint parentCount
	{
		 get { } //Length: 8
	}

	public ulong* parents
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentParentListEXT(void* next, uint parentCount, ulong* parents) { }

	public XrSpatialComponentParentListEXT(uint parentCount, ulong* parents) { }

	public XrSpatialComponentParentListEXT(void* next, NativeArray<ulong> parents) { }

	public XrSpatialComponentParentListEXT(NativeArray<ulong> parents) { }

	public XrSpatialComponentParentListEXT(void* next, ReadOnly<ulong> parents) { }

	public XrSpatialComponentParentListEXT(ReadOnly<ulong> parents) { }

	public void* get_next() { }

	public uint get_parentCount() { }

	public ulong* get_parents() { }

	public XrStructureType get_type() { }

}

