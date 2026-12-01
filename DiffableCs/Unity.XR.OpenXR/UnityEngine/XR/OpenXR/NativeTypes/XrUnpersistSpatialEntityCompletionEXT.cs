namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrUnpersistSpatialEntityCompletionEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private void* <next>k__BackingField; //Field offset: 0x8
	private XrResult <futureResult>k__BackingField; //Field offset: 0x10
	private XrSpatialPersistenceContextResultEXT <unpersistResult>k__BackingField; //Field offset: 0x14

	public static XrUnpersistSpatialEntityCompletionEXT defaultValue
	{
		 get { } //Length: 24
	}

	public XrResult futureResult
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public void* next
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialPersistenceContextResultEXT unpersistResult
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrUnpersistSpatialEntityCompletionEXT(void* next, XrResult futureResult, XrSpatialPersistenceContextResultEXT unpersistResult) { }

	public XrUnpersistSpatialEntityCompletionEXT(XrResult futureResult, XrSpatialPersistenceContextResultEXT unpersistResult) { }

	public static XrUnpersistSpatialEntityCompletionEXT get_defaultValue() { }

	public XrResult get_futureResult() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

	public XrSpatialPersistenceContextResultEXT get_unpersistResult() { }

	public void set_futureResult(XrResult value) { }

	public void set_next(void* value) { }

	public void set_unpersistResult(XrSpatialPersistenceContextResultEXT value) { }

}

