namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialCapabilityComponentTypesEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <componentTypeCapacityInput>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private uint <componentTypeCountOutput>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private XrSpatialComponentTypeEXT* <componentTypes>k__BackingField; //Field offset: 0x18

	public uint componentTypeCapacityInput
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint componentTypeCountOutput
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XrSpatialComponentTypeEXT* componentTypes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public static XrSpatialCapabilityComponentTypesEXT defaultValue
	{
		 get { } //Length: 32
	}

	public void* next
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public XrSpatialCapabilityComponentTypesEXT(void* next, uint componentTypeCapacityInput, uint componentTypeCountOutput, XrSpatialComponentTypeEXT* componentTypes) { }

	public XrSpatialCapabilityComponentTypesEXT(uint componentTypeCapacityInput, uint componentTypeCountOutput, XrSpatialComponentTypeEXT* componentTypes) { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_componentTypeCapacityInput() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_componentTypeCountOutput() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrSpatialComponentTypeEXT* get_componentTypes() { }

	public static XrSpatialCapabilityComponentTypesEXT get_defaultValue() { }

	[CompilerGenerated]
	[IsReadOnly]
	public void* get_next() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrStructureType get_type() { }

	[CompilerGenerated]
	public void set_componentTypeCapacityInput(uint value) { }

	[CompilerGenerated]
	public void set_componentTypeCountOutput(uint value) { }

	[CompilerGenerated]
	public void set_componentTypes(XrSpatialComponentTypeEXT* value) { }

	[CompilerGenerated]
	public void set_next(void* value) { }

}

