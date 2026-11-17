namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentPersistenceListEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <persistDataCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrSpatialPersistenceDataEXT* <persistData>k__BackingField; //Field offset: 0x18

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialPersistenceDataEXT* persistData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint persistDataCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialComponentPersistenceListEXT(void* next, uint persistDataCount, XrSpatialPersistenceDataEXT* persistData) { }

	public XrSpatialComponentPersistenceListEXT(uint persistDataCount, XrSpatialPersistenceDataEXT* persistData) { }

	public XrSpatialComponentPersistenceListEXT(void* next, NativeArray<XrSpatialPersistenceDataEXT> persistData) { }

	public XrSpatialComponentPersistenceListEXT(NativeArray<XrSpatialPersistenceDataEXT> persistData) { }

	public XrSpatialComponentPersistenceListEXT(void* next, ReadOnly<XrSpatialPersistenceDataEXT> persistData) { }

	public XrSpatialComponentPersistenceListEXT(ReadOnly<XrSpatialPersistenceDataEXT> persistData) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrSpatialPersistenceDataEXT* get_persistData() { }

	[CompilerGenerated]
	public uint get_persistDataCount() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

