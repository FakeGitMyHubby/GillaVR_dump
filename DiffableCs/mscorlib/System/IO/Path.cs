namespace System.IO;

[ComVisible(True)]
public static class Path
{
	private delegate WriteDelegate
	{

		public WriteDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(byte[] buffer, int offset, int count, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(byte[] buffer, int offset, int count) { }

	}

	[Obsolete("see GetInvalidPathChars and GetInvalidFileNameChars methods.")]
	public static readonly char[] InvalidPathChars; //Field offset: 0x0
	public static readonly char AltDirectorySeparatorChar; //Field offset: 0x8
	public static readonly char DirectorySeparatorChar; //Field offset: 0xA
	public static readonly char PathSeparator; //Field offset: 0xC
	internal static readonly string DirectorySeparatorStr; //Field offset: 0x10
	public static readonly char VolumeSeparatorChar; //Field offset: 0x18
	internal static readonly char[] PathSeparatorChars; //Field offset: 0x20
	private static readonly bool dirEqualsVolume; //Field offset: 0x28
	internal static readonly char[] trimEndCharsWindows; //Field offset: 0x30
	internal static readonly char[] trimEndCharsUnix; //Field offset: 0x38

	private static Path() { }

	private static string CanonicalizePath(string path) { }

	public static string ChangeExtension(string path, string extension) { }

	internal static string CleanPath(string s) { }

	public static string Combine(string path1, string path2, string path3, string path4) { }

	public static string Combine(string path1, string path2) { }

	public static string Combine(string[] paths) { }

	public static string Combine(string path1, string path2, string path3) { }

	private static int findExtension(string path) { }

	private static string get_temp_path() { }

	public static string GetDirectoryName(string path) { }

	public static ReadOnlySpan<char> GetDirectoryName(ReadOnlySpan<char> path) { }

	public static string GetExtension(string path) { }

	public static string GetFileName(string path) { }

	public static ReadOnlySpan<char> GetFileName(ReadOnlySpan<char> path) { }

	public static string GetFileNameWithoutExtension(string path) { }

	public static string GetFullPath(string path) { }

	internal static string GetFullPathInternal(string path) { }

	public static char[] GetInvalidPathChars() { }

	public static string GetPathRoot(string path) { }

	public static string GetTempPath() { }

	public static bool HasExtension(string path) { }

	internal static string InsecureGetFullPath(string path) { }

	internal static bool IsDirectorySeparator(char c) { }

	public static bool IsPathRooted(ReadOnlySpan<char> path) { }

	public static bool IsPathRooted(string path) { }

	public static string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2) { }

	public static string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3) { }

	private static string JoinInternal(ReadOnlySpan<char> first, ReadOnlySpan<char> second) { }

	private static string JoinInternal(ReadOnlySpan<char> first, ReadOnlySpan<char> second, ReadOnlySpan<char> third) { }

	public static bool TryJoin(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, Span<char> destination, out int charsWritten) { }

}

