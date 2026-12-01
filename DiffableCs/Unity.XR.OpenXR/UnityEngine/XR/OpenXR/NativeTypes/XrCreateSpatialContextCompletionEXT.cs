namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrCreateSpatialContextCompletionEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private void* <next>k__BackingField; //Field offset: 0x8
	private XrResult <futureResult>k__BackingField; //Field offset: 0x10
	private ulong <spatialContext>k__BackingField; //Field offset: 0x18

	public static XrCreateSpatialContextCompletionEXT defaultValue
	{
		 get { } //Length: 36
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

	public ulong spatialContext
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrCreateSpatialContextCompletionEXT(void* next, XrResult futureResult, ulong spatialContext) { }

	public XrCreateSpatialContextCompletionEXT(XrResult futureResult, ulong spatialContext) { }

	public static XrCreateSpatialContextCompletionEXT get_defaultValue() { }

	public XrResult get_futureResult() { }

	public void* get_next() { }

	public ulong get_spatialContext() { }

	public XrStructureType get_type() { }

	public void set_futureResult(XrResult value) { }

	public void set_next(void* value) { }

	public void set_spatialContext(ulong value) { }

}

