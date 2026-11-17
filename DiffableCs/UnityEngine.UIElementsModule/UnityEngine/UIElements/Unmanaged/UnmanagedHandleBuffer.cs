namespace UnityEngine.UIElements.Unmanaged;

[DefaultMember("Item")]
[NativeClass("UnmanagedHandleBuffer")]
[NativeHeader("Modules/UIElements/Core/Native/Unmanaged/UnmanagedList.h")]
internal struct UnmanagedHandleBuffer : T
{
	private static readonly UnmanagedHandleBuffer k_Uncreated; //Field offset: 0x0
	[NativeName("data")]
	private nint m_Data; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 60
	}

	public ReadOnlySpan<UnmanagedDataHandle> ReadOnlySpan
	{
		 get { } //Length: 228
	}

	[NativeName("CreateTemporary")]
	private void _CreateTemporary() { }

	public static UnmanagedHandleBuffer CreateTemporary() { }

	public void Dispose() { }

	public int get_Count() { }

	public ReadOnlySpan<UnmanagedDataHandle> get_ReadOnlySpan() { }

	private nint GetPtr(int index) { }

	[NativeName("Count")]
	private int NativeCount() { }

	public static UnmanagedHandleBuffer None() { }

}

