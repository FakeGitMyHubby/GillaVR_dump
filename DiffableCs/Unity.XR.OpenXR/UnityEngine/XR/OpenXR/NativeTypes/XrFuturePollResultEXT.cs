namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrFuturePollResultEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private void* <next>k__BackingField; //Field offset: 0x8
	private XrFutureStateEXT <state>k__BackingField; //Field offset: 0x10

	public static XrFuturePollResultEXT defaultValue
	{
		 get { } //Length: 28
	}

	public void* next
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrFutureStateEXT state
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrFuturePollResultEXT(void* next, XrFutureStateEXT state) { }

	public XrFuturePollResultEXT(XrFutureStateEXT state) { }

	public static XrFuturePollResultEXT get_defaultValue() { }

	public void* get_next() { }

	public XrFutureStateEXT get_state() { }

	public XrStructureType get_type() { }

	public void set_next(void* value) { }

	public void set_state(XrFutureStateEXT value) { }

}

