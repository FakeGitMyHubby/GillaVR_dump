namespace System.Runtime.InteropServices;

public sealed class UnmanagedFunctionPointerAttribute : Attribute
{
	private CallingConvention m_callingConvention; //Field offset: 0x10

	public CallingConvention CallingConvention
	{
		 get { } //Length: 8
	}

	public UnmanagedFunctionPointerAttribute(CallingConvention callingConvention) { }

	public CallingConvention get_CallingConvention() { }

}

