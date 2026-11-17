namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrFutureCompletionBaseHeaderEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly XrResult <futureResult>k__BackingField; //Field offset: 0x10

	public XrResult futureResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrFutureCompletionBaseHeaderEXT(XrStructureType type, void* next, XrResult futureResult) { }

	public XrFutureCompletionBaseHeaderEXT(XrStructureType type, XrResult futureResult) { }

	[CompilerGenerated]
	public XrResult get_futureResult() { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

