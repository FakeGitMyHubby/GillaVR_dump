namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentBounded3DListEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <boundCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrBoxf* <bounds>k__BackingField; //Field offset: 0x18

	public uint boundCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrBoxf* bounds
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

	public XrSpatialComponentBounded3DListEXT(void* next, uint boundCount, XrBoxf* bounds) { }

	public XrSpatialComponentBounded3DListEXT(uint boundCount, XrBoxf* bounds) { }

	public XrSpatialComponentBounded3DListEXT(void* next, NativeArray<XrBoxf> bounds) { }

	public XrSpatialComponentBounded3DListEXT(NativeArray<XrBoxf> bounds) { }

	public XrSpatialComponentBounded3DListEXT(void* next, ReadOnly<XrBoxf> bounds) { }

	public XrSpatialComponentBounded3DListEXT(ReadOnly<XrBoxf> bounds) { }

	[CompilerGenerated]
	public uint get_boundCount() { }

	[CompilerGenerated]
	public XrBoxf* get_bounds() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

