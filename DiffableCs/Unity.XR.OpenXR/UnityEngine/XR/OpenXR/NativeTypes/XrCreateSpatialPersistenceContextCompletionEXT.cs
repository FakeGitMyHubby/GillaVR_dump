namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrCreateSpatialPersistenceContextCompletionEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private void* <next>k__BackingField; //Field offset: 0x8
	private XrResult <futureResult>k__BackingField; //Field offset: 0x10
	private XrSpatialPersistenceContextResultEXT <createResult>k__BackingField; //Field offset: 0x14
	private ulong <persistenceContext>k__BackingField; //Field offset: 0x18

	public XrSpatialPersistenceContextResultEXT createResult
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public static XrCreateSpatialPersistenceContextCompletionEXT defaultValue
	{
		 get { } //Length: 32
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

	public ulong persistenceContext
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrCreateSpatialPersistenceContextCompletionEXT(void* next, XrResult futureResult, XrSpatialPersistenceContextResultEXT createResult, ulong persistenceContext) { }

	public XrCreateSpatialPersistenceContextCompletionEXT(XrResult futureResult, XrSpatialPersistenceContextResultEXT createResult, ulong persistenceContext) { }

	public XrSpatialPersistenceContextResultEXT get_createResult() { }

	public static XrCreateSpatialPersistenceContextCompletionEXT get_defaultValue() { }

	public XrResult get_futureResult() { }

	public void* get_next() { }

	public ulong get_persistenceContext() { }

	public XrStructureType get_type() { }

	public void set_createResult(XrSpatialPersistenceContextResultEXT value) { }

	public void set_futureResult(XrResult value) { }

	public void set_next(void* value) { }

	public void set_persistenceContext(ulong value) { }

}

