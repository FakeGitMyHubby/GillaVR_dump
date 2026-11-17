namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialPersistenceDataEXT : IComparable<FixedList512Bytes<T>>
{
	[CompilerGenerated]
	private readonly XrUuid <persistUuid>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly XrSpatialPersistenceStateEXT <persistState>k__BackingField; //Field offset: 0x10

	public XrSpatialPersistenceStateEXT persistState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrUuid persistUuid
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public XrSpatialPersistenceDataEXT(XrUuid persistUuid, XrSpatialPersistenceStateEXT persistState) { }

	public bool Equals(XrSpatialPersistenceDataEXT other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public XrSpatialPersistenceStateEXT get_persistState() { }

	[CompilerGenerated]
	public XrUuid get_persistUuid() { }

	public override int GetHashCode() { }

}

