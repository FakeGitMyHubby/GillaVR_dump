namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrFuturePollResultEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private XrFutureStateEXT <state>k__BackingField; //Field offset: 0x10

	public static XrFuturePollResultEXT defaultValue
	{
		 get { } //Length: 28
	}

	public void* next
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XrFutureStateEXT state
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

	public XrFuturePollResultEXT(void* next, XrFutureStateEXT state) { }

	public XrFuturePollResultEXT(XrFutureStateEXT state) { }

	public static XrFuturePollResultEXT get_defaultValue() { }

	[CompilerGenerated]
	[IsReadOnly]
	public void* get_next() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrFutureStateEXT get_state() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrStructureType get_type() { }

	[CompilerGenerated]
	public void set_next(void* value) { }

	[CompilerGenerated]
	public void set_state(XrFutureStateEXT value) { }

}

