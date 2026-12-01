namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialPersistenceContextCreateInfoEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly XrSpatialPersistenceScopeEXT <scope>k__BackingField; //Field offset: 0x10

	public void* next
	{
		 get { } //Length: 8
	}

	public XrSpatialPersistenceScopeEXT scope
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialPersistenceContextCreateInfoEXT(void* next, XrSpatialPersistenceScopeEXT scope) { }

	public XrSpatialPersistenceContextCreateInfoEXT(XrSpatialPersistenceScopeEXT scope) { }

	public void* get_next() { }

	public XrSpatialPersistenceScopeEXT get_scope() { }

	public XrStructureType get_type() { }

}

