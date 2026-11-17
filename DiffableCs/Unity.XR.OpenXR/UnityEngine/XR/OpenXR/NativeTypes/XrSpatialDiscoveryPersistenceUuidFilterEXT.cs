namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialDiscoveryPersistenceUuidFilterEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <persistedUuidCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrUuid* <persistedUuids>k__BackingField; //Field offset: 0x18

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint persistedUuidCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrUuid* persistedUuids
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(void* next, uint persistedUuidCount, XrUuid* persistedUuids) { }

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(uint persistedUuidCount, XrUuid* persistedUuids) { }

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(void* next, NativeArray<XrUuid> persistedUuids) { }

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(NativeArray<XrUuid> persistedUuids) { }

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(void* next, ReadOnly<XrUuid> persistedUuids) { }

	public XrSpatialDiscoveryPersistenceUuidFilterEXT(ReadOnly<XrUuid> persistedUuids) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public uint get_persistedUuidCount() { }

	[CompilerGenerated]
	public XrUuid* get_persistedUuids() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

