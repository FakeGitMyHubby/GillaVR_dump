namespace System.Runtime.InteropServices;

public abstract class CriticalHandle : CriticalFinalizerObject, T
{
	protected nint handle; //Field offset: 0x10
	private bool _isClosed; //Field offset: 0x18

	public bool IsClosed
	{
		 get { } //Length: 8
	}

	public abstract bool IsInvalid
	{
		 get { } //Length: 0
	}

	protected CriticalHandle(nint invalidHandleValue) { }

	private void Cleanup() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	private static void FireCustomerDebugProbe() { }

	public bool get_IsClosed() { }

	public abstract bool get_IsInvalid() { }

	protected abstract bool ReleaseHandle() { }

	protected void SetHandle(nint handle) { }

}

