namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialPersistenceDataEXT : T
{
	private readonly XrUuid <persistUuid>k__BackingField; //Field offset: 0x0
	private readonly XrSpatialPersistenceStateEXT <persistState>k__BackingField; //Field offset: 0x10

	public XrSpatialPersistenceStateEXT persistState
	{
		 get { } //Length: 8
	}

	public XrUuid persistUuid
	{
		 get { } //Length: 12
	}

	public XrSpatialPersistenceDataEXT(XrUuid persistUuid, XrSpatialPersistenceStateEXT persistState) { }

	public bool Equals(XrSpatialPersistenceDataEXT other) { }

	public override bool Equals(object obj) { }

	public XrSpatialPersistenceStateEXT get_persistState() { }

	public XrUuid get_persistUuid() { }

	public override int GetHashCode() { }

}

