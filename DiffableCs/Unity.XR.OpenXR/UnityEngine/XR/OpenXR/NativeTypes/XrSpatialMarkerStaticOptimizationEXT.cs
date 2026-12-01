namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialMarkerStaticOptimizationEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <optimizeForStaticMarker>k__BackingField; //Field offset: 0x10

	public void* next
	{
		 get { } //Length: 8
	}

	public uint optimizeForStaticMarker
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialMarkerStaticOptimizationEXT(void* next, bool optimizeForStaticMarker) { }

	public XrSpatialMarkerStaticOptimizationEXT(bool optimizeForStaticMarker) { }

	public void* get_next() { }

	public uint get_optimizeForStaticMarker() { }

	public XrStructureType get_type() { }

}

