namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentDataQueryConditionEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <componentTypeCount>k__BackingField; //Field offset: 0x10
	private readonly XrSpatialComponentTypeEXT* <componentTypes>k__BackingField; //Field offset: 0x18

	public uint componentTypeCount
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentTypeEXT* componentTypes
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

	public XrSpatialComponentDataQueryConditionEXT(void* next, uint componentTypeCount, XrSpatialComponentTypeEXT* componentTypes) { }

	public XrSpatialComponentDataQueryConditionEXT(uint componentTypeCount, XrSpatialComponentTypeEXT* componentTypes) { }

	public XrSpatialComponentDataQueryConditionEXT(void* next, NativeArray<XrSpatialComponentTypeEXT> componentTypes) { }

	public XrSpatialComponentDataQueryConditionEXT(NativeArray<XrSpatialComponentTypeEXT> componentTypes) { }

	public uint get_componentTypeCount() { }

	public XrSpatialComponentTypeEXT* get_componentTypes() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

