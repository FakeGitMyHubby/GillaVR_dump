namespace Microsoft.Win32.SafeHandles;

public sealed class SafeWaitHandle : SafeHandleZeroOrMinusOneIsInvalid
{

	[ReliabilityContract(3, 1)]
	public SafeWaitHandle(nint existingHandle, bool ownsHandle) { }

	protected override bool ReleaseHandle() { }

}

