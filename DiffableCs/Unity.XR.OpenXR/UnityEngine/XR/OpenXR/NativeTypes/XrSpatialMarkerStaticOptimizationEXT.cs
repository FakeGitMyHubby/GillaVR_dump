namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialMarkerStaticOptimizationEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <optimizeForStaticMarker>k__BackingField; //Field offset: 0x10

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint optimizeForStaticMarker
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialMarkerStaticOptimizationEXT(void* next, bool optimizeForStaticMarker) { }

	public XrSpatialMarkerStaticOptimizationEXT(bool optimizeForStaticMarker) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public uint get_optimizeForStaticMarker() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

