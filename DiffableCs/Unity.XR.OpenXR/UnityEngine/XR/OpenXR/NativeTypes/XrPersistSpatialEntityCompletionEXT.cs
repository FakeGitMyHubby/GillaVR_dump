namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrPersistSpatialEntityCompletionEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private XrResult <futureResult>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private XrSpatialPersistenceContextResultEXT <persistResult>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private XrUuid <persistUuid>k__BackingField; //Field offset: 0x18

	public static XrPersistSpatialEntityCompletionEXT defaultValue
	{
		 get { } //Length: 52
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

	public XrSpatialPersistenceContextResultEXT persistResult
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XrUuid persistUuid
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public XrPersistSpatialEntityCompletionEXT(void* next, XrResult futureResult, XrSpatialPersistenceContextResultEXT persistResult, XrUuid persistUuid) { }

	public XrPersistSpatialEntityCompletionEXT(XrResult futureResult, XrSpatialPersistenceContextResultEXT persistResult, XrUuid persistUuid) { }

	public static XrPersistSpatialEntityCompletionEXT get_defaultValue() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrResult get_futureResult() { }

	[CompilerGenerated]
	[IsReadOnly]
	public void* get_next() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrSpatialPersistenceContextResultEXT get_persistResult() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrUuid get_persistUuid() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrStructureType get_type() { }

	[CompilerGenerated]
	public void set_futureResult(XrResult value) { }

	[CompilerGenerated]
	public void set_next(void* value) { }

	[CompilerGenerated]
	public void set_persistResult(XrSpatialPersistenceContextResultEXT value) { }

	[CompilerGenerated]
	public void set_persistUuid(XrUuid value) { }

}

