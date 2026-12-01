namespace Unity.IO.LowLevel.Unsafe;

public static class AsyncReadManager
{

	internal static JobHandle CloseFileAsync(in FileHandle fileHandle, JobHandle dependency) { }

	private static void CloseFileAsync_Injected(in FileHandle fileHandle, in JobHandle dependency, out JobHandle ret) { }

	public static ReadHandle GetFileInfo(string filename, FileInfoResult* result) { }

	private static ReadHandle GetFileInfoInternal(string filename, void* cmd) { }

	private static void GetFileInfoInternal_Injected(ref ManagedSpanWrapper filename, void* cmd, out ReadHandle ret) { }

	public static FileHandle OpenFileAsync(string fileName) { }

	private static FileHandle OpenFileAsync_Internal(string fileName) { }

	private static void OpenFileAsync_Internal_Injected(ref ManagedSpanWrapper fileName, out FileHandle ret) { }

	public static ReadHandle Read(in FileHandle fileHandle, ReadCommandArray readCmdArray) { }

	private static ReadHandle ReadWithHandlesInternal_NativeCopy(in FileHandle fileHandle, void* readCmdArray) { }

	private static void ReadWithHandlesInternal_NativeCopy_Injected(in FileHandle fileHandle, void* readCmdArray, out ReadHandle ret) { }

}

