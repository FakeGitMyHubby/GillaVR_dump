namespace System.Runtime.InteropServices;

public abstract class SafeHandle : CriticalFinalizerObject, T
{
	private const int RefCount_Mask = null; //Field offset: 0x0
	private const int RefCount_One = null; //Field offset: 0x0
	protected nint handle; //Field offset: 0x10
	private int _state; //Field offset: 0x18
	private bool _ownsHandle; //Field offset: 0x1C
	private bool _fullyInitialized; //Field offset: 0x1D

	public bool IsClosed
	{
		[ReliabilityContract(3, 2)]
		 get { } //Length: 12
	}

	public abstract bool IsInvalid
	{
		[ReliabilityContract(3, 2)]
		 get { } //Length: 0
	}

	[ReliabilityContract(3, 1)]
	protected SafeHandle(nint invalidHandleValue, bool ownsHandle) { }

	[ReliabilityContract(3, 2)]
	public void Close() { }

	[ReliabilityContract(3, 1)]
	public void DangerousAddRef(ref bool success) { }

	[ReliabilityContract(3, 2)]
	public nint DangerousGetHandle() { }

	[ReliabilityContract(3, 2)]
	public void DangerousRelease() { }

	private void DangerousReleaseInternal(bool dispose) { }

	[ReliabilityContract(3, 2)]
	public void Dispose() { }

	[ReliabilityContract(3, 2)]
	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	[ReliabilityContract(3, 2)]
	public bool get_IsClosed() { }

	[ReliabilityContract(3, 2)]
	public abstract bool get_IsInvalid() { }

	private void InternalDispose() { }

	private void InternalFinalize() { }

	[ReliabilityContract(3, 2)]
	protected abstract bool ReleaseHandle() { }

	[ReliabilityContract(3, 2)]
	protected void SetHandle(nint handle) { }

	[ReliabilityContract(3, 2)]
	public void SetHandleAsInvalid() { }

}

