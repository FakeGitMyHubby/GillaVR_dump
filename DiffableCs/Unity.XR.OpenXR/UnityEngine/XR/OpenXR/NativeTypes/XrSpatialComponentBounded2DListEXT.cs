namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentBounded2DListEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <boundCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrSpatialBounded2DDataEXT* <bounds>k__BackingField; //Field offset: 0x18

	public uint boundCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialBounded2DDataEXT* bounds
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

	public XrSpatialComponentBounded2DListEXT(void* next, uint boundCount, XrSpatialBounded2DDataEXT* bounds) { }

	public XrSpatialComponentBounded2DListEXT(uint boundCount, XrSpatialBounded2DDataEXT* bounds) { }

	public XrSpatialComponentBounded2DListEXT(void* next, NativeArray<XrSpatialBounded2DDataEXT> bounds) { }

	public XrSpatialComponentBounded2DListEXT(NativeArray<XrSpatialBounded2DDataEXT> bounds) { }

	public XrSpatialComponentBounded2DListEXT(void* next, ReadOnly<XrSpatialBounded2DDataEXT> bounds) { }

	public XrSpatialComponentBounded2DListEXT(ReadOnly<XrSpatialBounded2DDataEXT> bounds) { }

	[CompilerGenerated]
	public uint get_boundCount() { }

	[CompilerGenerated]
	public XrSpatialBounded2DDataEXT* get_bounds() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

