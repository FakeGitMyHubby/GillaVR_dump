namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialCapabilityComponentTypesEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private void* <next>k__BackingField; //Field offset: 0x8
	private uint <componentTypeCapacityInput>k__BackingField; //Field offset: 0x10
	private uint <componentTypeCountOutput>k__BackingField; //Field offset: 0x14
	private XrSpatialComponentTypeEXT* <componentTypes>k__BackingField; //Field offset: 0x18

	public uint componentTypeCapacityInput
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public uint componentTypeCountOutput
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrSpatialComponentTypeEXT* componentTypes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public static XrSpatialCapabilityComponentTypesEXT defaultValue
	{
		 get { } //Length: 32
	}

	public void* next
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialCapabilityComponentTypesEXT(void* next, uint componentTypeCapacityInput, uint componentTypeCountOutput, XrSpatialComponentTypeEXT* componentTypes) { }

	public XrSpatialCapabilityComponentTypesEXT(uint componentTypeCapacityInput, uint componentTypeCountOutput, XrSpatialComponentTypeEXT* componentTypes) { }

	public uint get_componentTypeCapacityInput() { }

	public uint get_componentTypeCountOutput() { }

	public XrSpatialComponentTypeEXT* get_componentTypes() { }

	public static XrSpatialCapabilityComponentTypesEXT get_defaultValue() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

	public void set_componentTypeCapacityInput(uint value) { }

	public void set_componentTypeCountOutput(uint value) { }

	public void set_componentTypes(XrSpatialComponentTypeEXT* value) { }

	public void set_next(void* value) { }

}

