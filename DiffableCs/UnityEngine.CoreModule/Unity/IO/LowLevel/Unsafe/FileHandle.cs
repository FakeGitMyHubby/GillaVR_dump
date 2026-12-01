namespace Unity.IO.LowLevel.Unsafe;

public struct FileHandle
{
	internal readonly nint fileCommandPtr; //Field offset: 0x0
	internal readonly int version; //Field offset: 0x8

	public JobHandle JobHandle
	{
		 get { } //Length: 144
	}

	public JobHandle Close(JobHandle dependency = null) { }

	public JobHandle get_JobHandle() { }

	private static JobHandle GetJobHandle_Internal(in FileHandle handle) { }

	private static void GetJobHandle_Internal_Injected(in FileHandle handle, out JobHandle ret) { }

	private static bool IsFileHandleValid(in FileHandle handle) { }

	public bool IsValid() { }

}

