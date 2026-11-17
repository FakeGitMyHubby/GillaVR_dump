namespace Unity.Collections;

[IsReadOnly]
[UnityMarshalAs(0, CustomMarshaller = typeof(BindingsMarshaller))]
public struct MemoryLabel
{
	internal enum CountOptions : int
	{
		Count = null,
		MaxCount = null,
	}

	[NativeDisableUnsafePtrRestriction]
	internal readonly nint pointer; //Field offset: 0x0
	internal readonly Allocator allocator; //Field offset: 0x8

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public MemoryLabel(string areaName, string objectName, Allocator allocator = null) { }

	public bool get_IsCreated() { }

	private static bool IsNullOrEmpty(string str) { }

	private static bool IsNullOrEmpty__Unmanaged(byte* name, int nameLen) { }

	public static bool SupportsAllocator(Allocator allocator) { }

}

