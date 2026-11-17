namespace System.Runtime.InteropServices;

public abstract class CriticalHandle : CriticalFinalizerObject, T
{
	protected nint handle; //Field offset: 0x10
	private bool _isClosed; //Field offset: 0x18

	public bool IsClosed
	{
		[ReliabilityContract(3, 2)]
		 get { } //Length: 8
	}

	public abstract bool IsInvalid
	{
		[ReliabilityContract(3, 2)]
		 get { } //Length: 0
	}

	[ReliabilityContract(3, 1)]
	protected CriticalHandle(nint invalidHandleValue) { }

	[ReliabilityContract(3, 2)]
	private void Cleanup() { }

	[ReliabilityContract(3, 2)]
	public void Dispose() { }

	[ReliabilityContract(3, 2)]
	protected virtual void Dispose(bool disposing) { }

	[ReliabilityContract(3, 2)]
	protected override void Finalize() { }

	private static void FireCustomerDebugProbe() { }

	[ReliabilityContract(3, 2)]
	public bool get_IsClosed() { }

	[ReliabilityContract(3, 2)]
	public abstract bool get_IsInvalid() { }

	[ReliabilityContract(3, 2)]
	protected abstract bool ReleaseHandle() { }

	[ReliabilityContract(3, 2)]
	protected void SetHandle(nint handle) { }

}

