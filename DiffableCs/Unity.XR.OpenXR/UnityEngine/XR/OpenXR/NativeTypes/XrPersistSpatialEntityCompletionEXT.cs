namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrPersistSpatialEntityCompletionEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private void* <next>k__BackingField; //Field offset: 0x8
	private XrResult <futureResult>k__BackingField; //Field offset: 0x10
	private XrSpatialPersistenceContextResultEXT <persistResult>k__BackingField; //Field offset: 0x14
	private XrUuid <persistUuid>k__BackingField; //Field offset: 0x18

	public static XrPersistSpatialEntityCompletionEXT defaultValue
	{
		 get { } //Length: 52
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

	public XrSpatialPersistenceContextResultEXT persistResult
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrUuid persistUuid
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrPersistSpatialEntityCompletionEXT(void* next, XrResult futureResult, XrSpatialPersistenceContextResultEXT persistResult, XrUuid persistUuid) { }

	public XrPersistSpatialEntityCompletionEXT(XrResult futureResult, XrSpatialPersistenceContextResultEXT persistResult, XrUuid persistUuid) { }

	public static XrPersistSpatialEntityCompletionEXT get_defaultValue() { }

	public XrResult get_futureResult() { }

	public void* get_next() { }

	public XrSpatialPersistenceContextResultEXT get_persistResult() { }

	public XrUuid get_persistUuid() { }

	public XrStructureType get_type() { }

	public void set_futureResult(XrResult value) { }

	public void set_next(void* value) { }

	public void set_persistResult(XrSpatialPersistenceContextResultEXT value) { }

	public void set_persistUuid(XrUuid value) { }

}

