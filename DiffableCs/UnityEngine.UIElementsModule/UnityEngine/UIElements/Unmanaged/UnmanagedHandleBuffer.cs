namespace UnityEngine.UIElements.Unmanaged;

internal struct UnmanagedHandleBuffer : T
{
	private static readonly UnmanagedHandleBuffer k_Uncreated; //Field offset: 0x0
	private nint m_Data; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 60
	}

	public ReadOnlySpan<UnmanagedDataHandle> ReadOnlySpan
	{
		 get { } //Length: 228
	}

	private void _CreateTemporary() { }

	public static UnmanagedHandleBuffer CreateTemporary() { }

	public void Dispose() { }

	public int get_Count() { }

	public ReadOnlySpan<UnmanagedDataHandle> get_ReadOnlySpan() { }

	private nint GetPtr(int index) { }

	private int NativeCount() { }

	public static UnmanagedHandleBuffer None() { }

}

