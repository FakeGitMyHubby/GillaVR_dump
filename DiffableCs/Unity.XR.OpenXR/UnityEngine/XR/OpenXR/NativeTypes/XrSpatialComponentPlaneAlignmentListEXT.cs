namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentPlaneAlignmentListEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <planeAlignmentCount>k__BackingField; //Field offset: 0x10
	private readonly XrSpatialPlaneAlignmentEXT* <planeAlignments>k__BackingField; //Field offset: 0x18

	public void* next
	{
		 get { } //Length: 8
	}

	public uint planeAlignmentCount
	{
		 get { } //Length: 8
	}

	public XrSpatialPlaneAlignmentEXT* planeAlignments
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentPlaneAlignmentListEXT(void* next, uint planeAlignmentCount, XrSpatialPlaneAlignmentEXT* planeAlignments) { }

	public XrSpatialComponentPlaneAlignmentListEXT(uint planeAlignmentCount, XrSpatialPlaneAlignmentEXT* planeAlignments) { }

	public XrSpatialComponentPlaneAlignmentListEXT(void* next, NativeArray<XrSpatialPlaneAlignmentEXT> planeAlignments) { }

	public XrSpatialComponentPlaneAlignmentListEXT(NativeArray<XrSpatialPlaneAlignmentEXT> planeAlignments) { }

	public XrSpatialComponentPlaneAlignmentListEXT(void* next, ReadOnly<XrSpatialPlaneAlignmentEXT> planeAlignments) { }

	public XrSpatialComponentPlaneAlignmentListEXT(ReadOnly<XrSpatialPlaneAlignmentEXT> planeAlignments) { }

	public void* get_next() { }

	public uint get_planeAlignmentCount() { }

	public XrSpatialPlaneAlignmentEXT* get_planeAlignments() { }

	public XrStructureType get_type() { }

}

