namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialDiscoveryPersistenceUuidFilterEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <persistedUuidCount>k__BackingField; //Field offset: 0x10
	private readonly XrUuid* <persistedUuids>k__BackingField; //Field offset: 0x18

	public void* next
	{
		 get { } //Length: 8
	}

	public uint persistedUuidCount
	{
		 get { } //Length: 8
	}

	public XrUuid* persistedUuids
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(void* next, uint persistedUuidCount, XrUuid* persistedUuids) { }

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(uint persistedUuidCount, XrUuid* persistedUuids) { }

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(void* next, NativeArray<XrUuid> persistedUuids) { }

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(NativeArray<XrUuid> persistedUuids) { }

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(void* next, ReadOnly<XrUuid> persistedUuids) { }

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(ReadOnly<XrUuid> persistedUuids) { }

	public void* get_next() { }

	public uint get_persistedUuidCount() { }

	public XrUuid* get_persistedUuids() { }

	public XrStructureType get_type() { }

}

