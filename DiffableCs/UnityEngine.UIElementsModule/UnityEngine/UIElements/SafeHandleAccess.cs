namespace UnityEngine.UIElements;

internal struct SafeHandleAccess
{
	private nint m_Handle; //Field offset: 0x0

	public SafeHandleAccess(nint ptr) { }

	public bool IsNull() { }

	public static nint op_Implicit(SafeHandleAccess a) { }

}

