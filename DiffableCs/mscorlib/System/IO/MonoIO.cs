namespace System.IO;

internal static class MonoIO
{
	public static readonly nint InvalidHandle; //Field offset: 0x0
	private static bool dump_handles; //Field offset: 0x8

	public static char AltDirectorySeparatorChar
	{
		 get { } //Length: 4
	}

	public static nint ConsoleError
	{
		 get { } //Length: 4
	}

	public static nint ConsoleInput
	{
		 get { } //Length: 4
	}

	public static nint ConsoleOutput
	{
		 get { } //Length: 4
	}

	public static char DirectorySeparatorChar
	{
		 get { } //Length: 4
	}

	public static char PathSeparator
	{
		 get { } //Length: 4
	}

	public static char VolumeSeparatorChar
	{
		 get { } //Length: 4
	}

	private static MonoIO() { }

	internal static bool Cancel(SafeHandle safeHandle, out MonoIOError error) { }

	private static bool Cancel_internal(nint handle, out MonoIOError error) { }

	public static bool Close(nint handle, out MonoIOError error) { }

	private static void DumpHandles() { }

	public static bool DuplicateHandle(nint source_process_handle, nint source_handle, nint target_process_handle, out nint target_handle, int access, int inherit, int options, out MonoIOError error) { }

	public static char get_AltDirectorySeparatorChar() { }

	public static nint get_ConsoleError() { }

	public static nint get_ConsoleInput() { }

	public static nint get_ConsoleOutput() { }

	public static char get_DirectorySeparatorChar() { }

	public static char get_PathSeparator() { }

	public static char get_VolumeSeparatorChar() { }

	public static string GetCurrentDirectory(out MonoIOError error) { }

	public static Exception GetException(MonoIOError error) { }

	public static Exception GetException(string path, MonoIOError error) { }

	public static MonoFileType GetFileType(SafeHandle safeHandle, out MonoIOError error) { }

	private static MonoFileType GetFileType(nint handle, out MonoIOError error) { }

	private static long GetLength(nint handle, out MonoIOError error) { }

	public static long GetLength(SafeHandle safeHandle, out MonoIOError error) { }

	public static nint Open(string filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error) { }

	private static nint Open(char* filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error) { }

	public static int Read(SafeHandle safeHandle, byte[] dest, int dest_offset, int count, out MonoIOError error) { }

	private static int Read(nint handle, byte[] dest, int dest_offset, int count, out MonoIOError error) { }

	public static bool RemapPath(string path, out string newPath) { }

	private static long Seek(nint handle, long offset, SeekOrigin origin, out MonoIOError error) { }

	public static long Seek(SafeHandle safeHandle, long offset, SeekOrigin origin, out MonoIOError error) { }

	private static bool SetLength(nint handle, long length, out MonoIOError error) { }

	public static bool SetLength(SafeHandle safeHandle, long length, out MonoIOError error) { }

	public static int Write(SafeHandle safeHandle, byte[] src, int src_offset, int count, out MonoIOError error) { }

	private static int Write(nint handle, in byte[] src, int src_offset, int count, out MonoIOError error) { }

}

