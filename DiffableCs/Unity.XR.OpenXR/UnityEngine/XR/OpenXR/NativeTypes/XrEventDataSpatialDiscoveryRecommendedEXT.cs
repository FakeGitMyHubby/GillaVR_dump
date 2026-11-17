namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrEventDataSpatialDiscoveryRecommendedEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ulong <spatialContext>k__BackingField; //Field offset: 0x10

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ulong spatialContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrEventDataSpatialDiscoveryRecommendedEXT(void* next, ulong spatialContext) { }

	public XrEventDataSpatialDiscoveryRecommendedEXT(ulong spatialContext) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public ulong get_spatialContext() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

