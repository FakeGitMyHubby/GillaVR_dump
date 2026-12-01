namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrEventDataSpatialDiscoveryRecommendedEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly ulong <spatialContext>k__BackingField; //Field offset: 0x10

	public void* next
	{
		 get { } //Length: 8
	}

	public ulong spatialContext
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrEventDataSpatialDiscoveryRecommendedEXT(void* next, ulong spatialContext) { }

	public XrEventDataSpatialDiscoveryRecommendedEXT(ulong spatialContext) { }

	public void* get_next() { }

	public ulong get_spatialContext() { }

	public XrStructureType get_type() { }

}

