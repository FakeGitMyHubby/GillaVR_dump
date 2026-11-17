namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialContextCreateInfoEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <capabilityConfigCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrSpatialCapabilityConfigurationBaseHeaderEXT** <capabilityConfigs>k__BackingField; //Field offset: 0x18

	public uint capabilityConfigCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialCapabilityConfigurationBaseHeaderEXT** capabilityConfigs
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

	public XrSpatialContextCreateInfoEXT(void* next, uint capabilityConfigCount, XrSpatialCapabilityConfigurationBaseHeaderEXT** capabilityConfigs) { }

	public XrSpatialContextCreateInfoEXT(uint capabilityConfigCount, XrSpatialCapabilityConfigurationBaseHeaderEXT** capabilityConfigs) { }

	public XrSpatialContextCreateInfoEXT(void* next, NativeArray<nint> capabilityConfigs) { }

	public XrSpatialContextCreateInfoEXT(NativeArray<nint> capabilityConfigs) { }

	public XrSpatialContextCreateInfoEXT(void* next, ReadOnly<nint> capabilityConfigs) { }

	public XrSpatialContextCreateInfoEXT(ReadOnly<nint> capabilityConfigs) { }

	[CompilerGenerated]
	public uint get_capabilityConfigCount() { }

	[CompilerGenerated]
	public XrSpatialCapabilityConfigurationBaseHeaderEXT** get_capabilityConfigs() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

