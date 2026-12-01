namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrFutureCompletionEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly XrResult <futureResult>k__BackingField; //Field offset: 0x10

	public XrResult futureResult
	{
		 get { } //Length: 8
	}

	public void* next
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrFutureCompletionEXT(void* next, XrResult futureResult) { }

	public XrFutureCompletionEXT(XrResult futureResult) { }

	public XrResult get_futureResult() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

