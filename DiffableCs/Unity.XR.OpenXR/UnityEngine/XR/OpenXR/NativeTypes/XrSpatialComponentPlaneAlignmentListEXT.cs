namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentPlaneAlignmentListEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <planeAlignmentCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrSpatialPlaneAlignmentEXT* <planeAlignments>k__BackingField; //Field offset: 0x18

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint planeAlignmentCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialPlaneAlignmentEXT* planeAlignments
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialComponentPlaneAlignmentListEXT(void* next, uint planeAlignmentCount, XrSpatialPlaneAlignmentEXT* planeAlignments) { }

	public XrSpatialComponentPlaneAlignmentListEXT(uint planeAlignmentCount, XrSpatialPlaneAlignmentEXT* planeAlignments) { }

	public XrSpatialComponentPlaneAlignmentListEXT(void* next, NativeArray<XrSpatialPlaneAlignmentEXT> planeAlignments) { }

	public XrSpatialComponentPlaneAlignmentListEXT(NativeArray<XrSpatialPlaneAlignmentEXT> planeAlignments) { }

	public XrSpatialComponentPlaneAlignmentListEXT(void* next, ReadOnly<XrSpatialPlaneAlignmentEXT> planeAlignments) { }

	public XrSpatialComponentPlaneAlignmentListEXT(ReadOnly<XrSpatialPlaneAlignmentEXT> planeAlignments) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public uint get_planeAlignmentCount() { }

	[CompilerGenerated]
	public XrSpatialPlaneAlignmentEXT* get_planeAlignments() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

