namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialEntityFromIdCreateInfoEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ulong <entityId>k__BackingField; //Field offset: 0x10

	public ulong entityId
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

	public XrSpatialEntityFromIdCreateInfoEXT(void* next, ulong entityId) { }

	public XrSpatialEntityFromIdCreateInfoEXT(ulong entityId) { }

	[CompilerGenerated]
	public ulong get_entityId() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

