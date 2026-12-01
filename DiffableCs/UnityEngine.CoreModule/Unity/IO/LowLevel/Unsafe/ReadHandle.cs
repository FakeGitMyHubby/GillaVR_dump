namespace Unity.IO.LowLevel.Unsafe;

public struct ReadHandle : Iterator<T>
{
	internal nint ptr; //Field offset: 0x0
	internal int version; //Field offset: 0x8

	public JobHandle JobHandle
	{
		 get { } //Length: 164
	}

	public ReadStatus Status
	{
		 get { } //Length: 204
	}

	public void Cancel() { }

	private static void CancelInternal(ReadHandle handle) { }

	private static void CancelInternal_Injected(in ReadHandle handle) { }

	public void Dispose() { }

	public JobHandle get_JobHandle() { }

	public ReadStatus get_Status() { }

	private static JobHandle GetJobHandle(ReadHandle handle) { }

	private static void GetJobHandle_Injected(in ReadHandle handle, out JobHandle ret) { }

	private static ReadStatus GetReadStatus(ReadHandle handle) { }

	private static ReadStatus GetReadStatus_Injected(in ReadHandle handle) { }

	private static bool IsReadHandleValid(ReadHandle handle) { }

	private static bool IsReadHandleValid_Injected(in ReadHandle handle) { }

	public bool IsValid() { }

	private static void ReleaseReadHandle(ReadHandle handle) { }

	private static void ReleaseReadHandle_Injected(in ReadHandle handle) { }

}

