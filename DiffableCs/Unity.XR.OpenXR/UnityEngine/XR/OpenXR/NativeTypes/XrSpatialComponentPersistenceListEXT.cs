namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentPersistenceListEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <persistDataCount>k__BackingField; //Field offset: 0x10
	private readonly XrSpatialPersistenceDataEXT* <persistData>k__BackingField; //Field offset: 0x18

	public void* next
	{
		 get { } //Length: 8
	}

	public XrSpatialPersistenceDataEXT* persistData
	{
		 get { } //Length: 8
	}

	public uint persistDataCount
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentPersistenceListEXT(void* next, uint persistDataCount, XrSpatialPersistenceDataEXT* persistData) { }

	public XrSpatialComponentPersistenceListEXT(uint persistDataCount, XrSpatialPersistenceDataEXT* persistData) { }

	public XrSpatialComponentPersistenceListEXT(void* next, NativeArray<XrSpatialPersistenceDataEXT> persistData) { }

	public XrSpatialComponentPersistenceListEXT(NativeArray<XrSpatialPersistenceDataEXT> persistData) { }

	public XrSpatialComponentPersistenceListEXT(void* next, ReadOnly<XrSpatialPersistenceDataEXT> persistData) { }

	public XrSpatialComponentPersistenceListEXT(ReadOnly<XrSpatialPersistenceDataEXT> persistData) { }

	public void* get_next() { }

	public XrSpatialPersistenceDataEXT* get_persistData() { }

	public uint get_persistDataCount() { }

	public XrStructureType get_type() { }

}

