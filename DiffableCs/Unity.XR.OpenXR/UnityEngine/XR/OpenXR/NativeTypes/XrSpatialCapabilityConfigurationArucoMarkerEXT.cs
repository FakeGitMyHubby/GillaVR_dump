namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialCapabilityConfigurationArucoMarkerEXT : T
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly XrSpatialCapabilityEXT <capability>k__BackingField; //Field offset: 0x10
	private readonly uint <enabledComponentCount>k__BackingField; //Field offset: 0x14
	private readonly XrSpatialComponentTypeEXT* <enabledComponents>k__BackingField; //Field offset: 0x18
	private readonly XrSpatialMarkerArucoDictEXT <arUcoDict>k__BackingField; //Field offset: 0x20

	public XrSpatialMarkerArucoDictEXT arUcoDict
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

	public XrSpatialCapabilityConfigurationArucoMarkerEXT(void* next, uint enabledComponentCount, XrSpatialComponentTypeEXT* enabledComponents, XrSpatialMarkerArucoDictEXT arUcoDict) { }

	public XrSpatialCapabilityConfigurationArucoMarkerEXT(uint enabledComponentCount, XrSpatialComponentTypeEXT* enabledComponents, XrSpatialMarkerArucoDictEXT arUcoDict) { }

	public XrSpatialCapabilityConfigurationArucoMarkerEXT(void* next, NativeArray<XrSpatialComponentTypeEXT> enabledComponents, XrSpatialMarkerArucoDictEXT arUcoDict) { }

	public XrSpatialCapabilityConfigurationArucoMarkerEXT(NativeArray<XrSpatialComponentTypeEXT> enabledComponents, XrSpatialMarkerArucoDictEXT arUcoDict) { }

	public XrSpatialCapabilityConfigurationArucoMarkerEXT(void* next, ReadOnly<XrSpatialComponentTypeEXT> enabledComponents, XrSpatialMarkerArucoDictEXT arUcoDict) { }

	public XrSpatialCapabilityConfigurationArucoMarkerEXT(ReadOnly<XrSpatialComponentTypeEXT> enabledComponents, XrSpatialMarkerArucoDictEXT arUcoDict) { }

	public XrSpatialMarkerArucoDictEXT get_arUcoDict() { }

	public XrSpatialCapabilityEXT get_capability() { }

	public uint get_enabledComponentCount() { }

	public XrSpatialComponentTypeEXT* get_enabledComponents() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

