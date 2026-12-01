namespace System.IO;

internal static class FileSystem
{

	private static bool CopyDanglingSymlink(string sourceFullPath, string destFullPath) { }

	public static void CopyFile(string sourceFullPath, string destFullPath, bool overwrite) { }

	public static void CreateDirectory(string fullPath) { }

	public static void DeleteFile(string fullPath) { }

	public static bool DirectoryExists(ReadOnlySpan<char> fullPath) { }

	private static bool DirectoryExists(ReadOnlySpan<char> fullPath, out ErrorInfo errorInfo) { }

	public static bool FileExists(ReadOnlySpan<char> fullPath) { }

	private static bool FileExists(ReadOnlySpan<char> fullPath, int fileType, out ErrorInfo errorInfo) { }

	private static void LinkOrCopyFile(string sourceFullPath, string destFullPath) { }

	public static void MoveFile(string sourceFullPath, string destFullPath) { }

	public static void RemoveDirectory(string fullPath, bool recursive) { }

	private static void RemoveDirectoryInternal(DirectoryInfo directory, bool recursive, bool throwOnTopLevelDirectoryNotFound) { }

	private static bool ShouldIgnoreDirectory(string name) { }

}

