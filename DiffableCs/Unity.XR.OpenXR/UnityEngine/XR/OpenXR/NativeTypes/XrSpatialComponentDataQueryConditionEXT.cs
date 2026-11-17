namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentDataQueryConditionEXT
{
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

	public XrSpatialComponentDataQueryConditionEXT(void* next, uint componentTypeCount, XrSpatialComponentTypeEXT* componentTypes) { }

	public XrSpatialComponentDataQueryConditionEXT(uint componentTypeCount, XrSpatialComponentTypeEXT* componentTypes) { }

	public XrSpatialComponentDataQueryConditionEXT(void* next, NativeArray<XrSpatialComponentTypeEXT> componentTypes) { }

	public XrSpatialComponentDataQueryConditionEXT(NativeArray<XrSpatialComponentTypeEXT> componentTypes) { }

	[CompilerGenerated]
	public uint get_componentTypeCount() { }

	[CompilerGenerated]
	public XrSpatialComponentTypeEXT* get_componentTypes() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

