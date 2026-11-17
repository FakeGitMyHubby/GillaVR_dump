namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialDiscoverySnapshotCreateInfoEXT
{
	public static XrSpatialDiscoverySnapshotCreateInfoEXT defaultValue; //Field offset: 0x0
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <componentTypeCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrSpatialComponentTypeEXT* <componentTypes>k__BackingField; //Field offset: 0x18

	public uint componentTypeCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialComponentTypeEXT* componentTypes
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

	private static XrSpatialDiscoverySnapshotCreateInfoEXT() { }

	public XrSpatialDiscoverySnapshotCreateInfoEXT(void* next, uint componentTypeCount, XrSpatialComponentTypeEXT* componentTypes) { }

	public XrSpatialDiscoverySnapshotCreateInfoEXT(uint componentTypeCount, XrSpatialComponentTypeEXT* componentTypes) { }

	public XrSpatialDiscoverySnapshotCreateInfoEXT(void* next, NativeArray<XrSpatialComponentTypeEXT> componentTypes) { }

	public XrSpatialDiscoverySnapshotCreateInfoEXT(NativeArray<XrSpatialComponentTypeEXT> componentTypes) { }

	public XrSpatialDiscoverySnapshotCreateInfoEXT(void* next, ReadOnly<XrSpatialComponentTypeEXT> componentTypes) { }

	public XrSpatialDiscoverySnapshotCreateInfoEXT(ReadOnly<XrSpatialComponentTypeEXT> componentTypes) { }

	[CompilerGenerated]
	public uint get_componentTypeCount() { }

	[CompilerGenerated]
	public XrSpatialComponentTypeEXT* get_componentTypes() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

