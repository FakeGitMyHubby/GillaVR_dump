namespace System.IO;

internal struct FileStatus
{
	private FileStatus _fileStatus; //Field offset: 0x0
	private int _fileStatusInitialized; //Field offset: 0x70
	[CompilerGenerated]
	private bool <InitiallyDirectory>k__BackingField; //Field offset: 0x74
	internal bool _isDirectory; //Field offset: 0x75
	private bool _exists; //Field offset: 0x76

	internal bool InitiallyDirectory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal void EnsureStatInitialized(ReadOnlySpan<char> path, bool continueOnError = null) { }

	[CompilerGenerated]
	[IsReadOnly]
	internal bool get_InitiallyDirectory() { }

	public FileAttributes GetAttributes(ReadOnlySpan<char> path, ReadOnlySpan<char> fileName) { }

	internal bool GetExists(ReadOnlySpan<char> path) { }

	internal long GetLength(ReadOnlySpan<char> path, bool continueOnError = null) { }

	internal static void Initialize(ref FileStatus status, bool isDirectory) { }

	internal bool IsReadOnly(ReadOnlySpan<char> path, bool continueOnError = null) { }

	public void Refresh(ReadOnlySpan<char> path) { }

	[CompilerGenerated]
	private void set_InitiallyDirectory(bool value) { }

}

