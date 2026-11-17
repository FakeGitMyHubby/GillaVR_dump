namespace System.Runtime.InteropServices;

[IsReadOnly]
public struct HandleRef
{
	private readonly object _wrapper; //Field offset: 0x0
	private readonly nint _handle; //Field offset: 0x8

	public nint Handle
	{
		 get { } //Length: 8
	}

	public HandleRef(object wrapper, nint handle) { }

	public nint get_Handle() { }

}

