namespace System.Runtime.InteropServices;

public abstract class SafeBuffer : SafeHandleZeroOrMinusOneIsInvalid
{
	private static readonly nuint Uninitialized; //Field offset: 0x0
	private nuint _numBytes; //Field offset: 0x20

	private static SafeBuffer() { }

	[CLSCompliant(False)]
	public void AcquirePointer(ref byte* pointer) { }

	private static InvalidOperationException NotInitialized() { }

	public void ReleasePointer() { }

}

