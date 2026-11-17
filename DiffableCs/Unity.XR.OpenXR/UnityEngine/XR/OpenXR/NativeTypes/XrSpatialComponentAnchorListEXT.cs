namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentAnchorListEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <locationCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrPosef* <locations>k__BackingField; //Field offset: 0x18

	public uint locationCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrPosef* locations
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

	public XrSpatialComponentAnchorListEXT(void* next, uint locationCount, XrPosef* locations) { }

	public XrSpatialComponentAnchorListEXT(uint locationCount, XrPosef* locations) { }

	public XrSpatialComponentAnchorListEXT(void* next, NativeArray<XrPosef> locations) { }

	public XrSpatialComponentAnchorListEXT(NativeArray<XrPosef> locations) { }

	public XrSpatialComponentAnchorListEXT(void* next, ReadOnly<XrPosef> locations) { }

	public XrSpatialComponentAnchorListEXT(ReadOnly<XrPosef> locations) { }

	[CompilerGenerated]
	public uint get_locationCount() { }

	[CompilerGenerated]
	public XrPosef* get_locations() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

