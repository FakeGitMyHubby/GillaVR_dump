namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialMarkerSizeEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly float <markerSideLength>k__BackingField; //Field offset: 0x10

	public float markerSideLength
	{
		 get { } //Length: 8
	}

	public void* next
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialMarkerSizeEXT(void* next, float markerSideLength) { }

	public XrSpatialMarkerSizeEXT(float markerSideLength) { }

	public float get_markerSideLength() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

