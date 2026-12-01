namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialContextCreateInfoEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <capabilityConfigCount>k__BackingField; //Field offset: 0x10
	private readonly XrSpatialCapabilityConfigurationBaseHeaderEXT** <capabilityConfigs>k__BackingField; //Field offset: 0x18

	public uint capabilityConfigCount
	{
		 get { } //Length: 8
	}

	public XrSpatialCapabilityConfigurationBaseHeaderEXT** capabilityConfigs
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

	public XrSpatialContextCreateInfoEXT(void* next, uint capabilityConfigCount, XrSpatialCapabilityConfigurationBaseHeaderEXT** capabilityConfigs) { }

	public XrSpatialContextCreateInfoEXT(uint capabilityConfigCount, XrSpatialCapabilityConfigurationBaseHeaderEXT** capabilityConfigs) { }

	public XrSpatialContextCreateInfoEXT(void* next, NativeArray<nint> capabilityConfigs) { }

	public XrSpatialContextCreateInfoEXT(NativeArray<nint> capabilityConfigs) { }

	public XrSpatialContextCreateInfoEXT(void* next, ReadOnly<nint> capabilityConfigs) { }

	public XrSpatialContextCreateInfoEXT(ReadOnly<nint> capabilityConfigs) { }

	public uint get_capabilityConfigCount() { }

	public XrSpatialCapabilityConfigurationBaseHeaderEXT** get_capabilityConfigs() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

