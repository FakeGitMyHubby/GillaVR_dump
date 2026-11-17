namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrUnpersistSpatialEntityCompletionEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private XrResult <futureResult>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private XrSpatialPersistenceContextResultEXT <unpersistResult>k__BackingField; //Field offset: 0x14

	public static XrUnpersistSpatialEntityCompletionEXT defaultValue
	{
		 get { } //Length: 24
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

	public XrStructureType type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public XrSpatialPersistenceContextResultEXT unpersistResult
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XrUnpersistSpatialEntityCompletionEXT(void* next, XrResult futureResult, XrSpatialPersistenceContextResultEXT unpersistResult) { }

	public XrUnpersistSpatialEntityCompletionEXT(XrResult futureResult, XrSpatialPersistenceContextResultEXT unpersistResult) { }

	public static XrUnpersistSpatialEntityCompletionEXT get_defaultValue() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrResult get_futureResult() { }

	[CompilerGenerated]
	[IsReadOnly]
	public void* get_next() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrStructureType get_type() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrSpatialPersistenceContextResultEXT get_unpersistResult() { }

	[CompilerGenerated]
	public void set_futureResult(XrResult value) { }

	[CompilerGenerated]
	public void set_next(void* value) { }

	[CompilerGenerated]
	public void set_unpersistResult(XrSpatialPersistenceContextResultEXT value) { }

}

