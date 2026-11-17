namespace System.IO;

public static class Directory
{

	public static DirectoryInfo CreateDirectory(string path) { }

	public static bool Exists(string path) { }

	public static string GetCurrentDirectory() { }

	public static string[] GetFiles(string path, string searchPattern) { }

	public static string[] GetFiles(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	internal static string InsecureGetCurrentDirectory() { }

	internal static IEnumerable<string> InternalEnumeratePaths(string path, string searchPattern, SearchTarget searchTarget, EnumerationOptions options) { }

	internal static string InternalGetDirectoryRoot(string path) { }

}

