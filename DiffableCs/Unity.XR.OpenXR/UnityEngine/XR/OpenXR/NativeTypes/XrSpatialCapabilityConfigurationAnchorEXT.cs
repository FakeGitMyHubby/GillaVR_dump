namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialCapabilityConfigurationAnchorEXT : T
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly XrSpatialCapabilityEXT <capability>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly uint <enabledComponentCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly XrSpatialComponentTypeEXT* <enabledComponents>k__BackingField; //Field offset: 0x18

	public XrSpatialCapabilityEXT capability
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint enabledComponentCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialComponentTypeEXT* enabledComponents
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

	public XrSpatialCapabilityConfigurationAnchorEXT(void* next, uint enabledComponentCount, XrSpatialComponentTypeEXT* enabledComponents) { }

	public XrSpatialCapabilityConfigurationAnchorEXT(uint enabledComponentCount, XrSpatialComponentTypeEXT* enabledComponents) { }

	public XrSpatialCapabilityConfigurationAnchorEXT(void* next, NativeArray<XrSpatialComponentTypeEXT> enabledComponents) { }

	public XrSpatialCapabilityConfigurationAnchorEXT(NativeArray<XrSpatialComponentTypeEXT> enabledComponents) { }

	public XrSpatialCapabilityConfigurationAnchorEXT(void* next, ReadOnly<XrSpatialComponentTypeEXT> enabledComponents) { }

	public XrSpatialCapabilityConfigurationAnchorEXT(ReadOnly<XrSpatialComponentTypeEXT> enabledComponents) { }

	[CompilerGenerated]
	public XrSpatialCapabilityEXT get_capability() { }

	[CompilerGenerated]
	public uint get_enabledComponentCount() { }

	[CompilerGenerated]
	public XrSpatialComponentTypeEXT* get_enabledComponents() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

