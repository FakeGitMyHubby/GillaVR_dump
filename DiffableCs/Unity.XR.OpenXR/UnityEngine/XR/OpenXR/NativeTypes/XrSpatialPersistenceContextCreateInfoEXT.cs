namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialPersistenceContextCreateInfoEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly XrSpatialPersistenceScopeEXT <scope>k__BackingField; //Field offset: 0x10

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialPersistenceScopeEXT scope
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialPersistenceContextCreateInfoEXT(void* next, XrSpatialPersistenceScopeEXT scope) { }

	public XrSpatialPersistenceContextCreateInfoEXT(XrSpatialPersistenceScopeEXT scope) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrSpatialPersistenceScopeEXT get_scope() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

