namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrCreateSpatialPersistenceContextCompletionEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private XrResult <futureResult>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private XrSpatialPersistenceContextResultEXT <createResult>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private ulong <persistenceContext>k__BackingField; //Field offset: 0x18

	public XrSpatialPersistenceContextResultEXT createResult
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public static XrCreateSpatialPersistenceContextCompletionEXT defaultValue
	{
		 get { } //Length: 32
	}

	public XrResult futureResult
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public void* next
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ulong persistenceContext
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public XrCreateSpatialPersistenceContextCompletionEXT(void* next, XrResult futureResult, XrSpatialPersistenceContextResultEXT createResult, ulong persistenceContext) { }

	public XrCreateSpatialPersistenceContextCompletionEXT(XrResult futureResult, XrSpatialPersistenceContextResultEXT createResult, ulong persistenceContext) { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrSpatialPersistenceContextResultEXT get_createResult() { }

	public static XrCreateSpatialPersistenceContextCompletionEXT get_defaultValue() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrResult get_futureResult() { }

	[CompilerGenerated]
	[IsReadOnly]
	public void* get_next() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_persistenceContext() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrStructureType get_type() { }

	[CompilerGenerated]
	public void set_createResult(XrSpatialPersistenceContextResultEXT value) { }

	[CompilerGenerated]
	public void set_futureResult(XrResult value) { }

	[CompilerGenerated]
	public void set_next(void* value) { }

	[CompilerGenerated]
	public void set_persistenceContext(ulong value) { }

}

