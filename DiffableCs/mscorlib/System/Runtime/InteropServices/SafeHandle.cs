namespace System.Runtime.InteropServices;

public abstract class SafeHandle : CriticalFinalizerObject, IDictionary<Type, IDictionary<string, KeyValuePair<Type, SetDelegate>>>
{
	private const int RefCount_Mask = null; //Field offset: 0x0
	private const int RefCount_One = null; //Field offset: 0x0
	protected nint handle; //Field offset: 0x10
	private int _state; //Field offset: 0x18
	private bool _ownsHandle; //Field offset: 0x1C
	private bool _fullyInitialized; //Field offset: 0x1D

	public bool IsClosed
	{
		 get { } //Length: 12
	}

	public abstract bool IsInvalid
	{
		 get { } //Length: 0
	}

	protected SafeHandle(nint invalidHandleValue, bool ownsHandle) { }

	public void Close() { }

	public void DangerousAddRef(ref bool success) { }

	public nint DangerousGetHandle() { }

	public void DangerousRelease() { }

	private void DangerousReleaseInternal(bool dispose) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public bool get_IsClosed() { }

	public abstract bool get_IsInvalid() { }

	private void InternalDispose() { }

	private void InternalFinalize() { }

	protected abstract bool ReleaseHandle() { }

	protected void SetHandle(nint handle) { }

	public void SetHandleAsInvalid() { }

}

