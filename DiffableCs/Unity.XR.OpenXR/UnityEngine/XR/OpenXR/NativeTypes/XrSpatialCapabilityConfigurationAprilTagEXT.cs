namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialCapabilityConfigurationAprilTagEXT : List<StatisticModel>
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly XrSpatialCapabilityEXT <capability>k__BackingField; //Field offset: 0x10
	private readonly uint <enabledComponentCount>k__BackingField; //Field offset: 0x14
	private readonly XrSpatialComponentTypeEXT* <enabledComponents>k__BackingField; //Field offset: 0x18
	private readonly XrSpatialMarkerAprilTagDictEXT <aprilDict>k__BackingField; //Field offset: 0x20

	public XrSpatialMarkerAprilTagDictEXT aprilDict
	{
		 get { } //Length: 8
	}

	public XrSpatialCapabilityEXT capability
	{
		 get { } //Length: 8
	}

	public uint enabledComponentCount
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentTypeEXT* enabledComponents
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

	public XrSpatialCapabilityConfigurationAprilTagEXT(void* next, uint enabledComponentCount, XrSpatialComponentTypeEXT* enabledComponents, XrSpatialMarkerAprilTagDictEXT aprilDict) { }

	public XrSpatialCapabilityConfigurationAprilTagEXT(uint enabledComponentCount, XrSpatialComponentTypeEXT* enabledComponents, XrSpatialMarkerAprilTagDictEXT aprilDict) { }

	public XrSpatialCapabilityConfigurationAprilTagEXT(void* next, NativeArray<XrSpatialComponentTypeEXT> enabledComponents, XrSpatialMarkerAprilTagDictEXT aprilDict) { }

	public XrSpatialCapabilityConfigurationAprilTagEXT(NativeArray<XrSpatialComponentTypeEXT> enabledComponents, XrSpatialMarkerAprilTagDictEXT aprilDict) { }

	public XrSpatialCapabilityConfigurationAprilTagEXT(void* next, ReadOnly<XrSpatialComponentTypeEXT> enabledComponents, XrSpatialMarkerAprilTagDictEXT aprilDict) { }

	public XrSpatialCapabilityConfigurationAprilTagEXT(ReadOnly<XrSpatialComponentTypeEXT> enabledComponents, XrSpatialMarkerAprilTagDictEXT aprilDict) { }

	public XrSpatialMarkerAprilTagDictEXT get_aprilDict() { }

	public XrSpatialCapabilityEXT get_capability() { }

	public uint get_enabledComponentCount() { }

	public XrSpatialComponentTypeEXT* get_enabledComponents() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

