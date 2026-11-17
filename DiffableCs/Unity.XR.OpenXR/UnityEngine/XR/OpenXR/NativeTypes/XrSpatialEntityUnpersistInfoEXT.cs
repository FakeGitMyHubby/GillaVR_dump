namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialEntityUnpersistInfoEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly XrUuid <persistUuid>k__BackingField; //Field offset: 0x10

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrUuid persistUuid
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialEntityUnpersistInfoEXT(void* next, XrUuid persistUuid) { }

	public XrSpatialEntityUnpersistInfoEXT(XrUuid persistUuid) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrUuid get_persistUuid() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

