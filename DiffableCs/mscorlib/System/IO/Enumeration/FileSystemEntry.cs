namespace System.IO.Enumeration;

public struct FileSystemEntry
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static SpanAction<char, ValueTuple<nint, int, nint, int, bool>> <>9__56_0; //Field offset: 0x8
		public static SpanAction<char, ValueTuple<nint, int, nint, int, nint, int, bool, ValueTuple<bool>>> <>9__57_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <JoinInternal>b__56_0(Span<char> destination, ValueTuple<nint, int, nint, int, bool> state) { }

		internal void <JoinInternal>b__57_0(Span<char> destination, ValueTuple<nint, int, nint, int, nint, int, bool, ValueTuple<bool>> state) { }

	}

	internal DirectoryEntry _directoryEntry; //Field offset: 0x0
	private FileStatus _status; //Field offset: 0x10
	private Span<char> _pathBuffer; //Field offset: 0x88
	private ReadOnlySpan<char> _fullPath; //Field offset: 0x98
	private ReadOnlySpan<char> _fileName; //Field offset: 0xA8
	private <_fileNameBuffer>e__FixedBuffer _fileNameBuffer; //Field offset: 0xB8
	private FileAttributes _initialAttributes; //Field offset: 0x2B8
	private ReadOnlySpan<char> <Directory>k__BackingField; //Field offset: 0x2C0
	private ReadOnlySpan<char> <RootDirectory>k__BackingField; //Field offset: 0x2D0
	private ReadOnlySpan<char> <OriginalRootDirectory>k__BackingField; //Field offset: 0x2E0

	public FileAttributes Attributes
	{
		 get { } //Length: 72
	}

	public ReadOnlySpan<char> Directory
	{
		 get { } //Length: 16
		private set { } //Length: 12
	}

	public ReadOnlySpan<char> FileName
	{
		 get { } //Length: 112
	}

	private ReadOnlySpan<char> FullPath
	{
		 get { } //Length: 308
	}

	public bool IsDirectory
	{
		 get { } //Length: 8
	}

	public ReadOnlySpan<char> OriginalRootDirectory
	{
		 get { } //Length: 16
		private set { } //Length: 12
	}

	public ReadOnlySpan<char> RootDirectory
	{
		 get { } //Length: 16
		private set { } //Length: 12
	}

	public FileAttributes get_Attributes() { }

	public ReadOnlySpan<char> get_Directory() { }

	public ReadOnlySpan<char> get_FileName() { }

	private ReadOnlySpan<char> get_FullPath() { }

	public bool get_IsDirectory() { }

	public ReadOnlySpan<char> get_OriginalRootDirectory() { }

	public ReadOnlySpan<char> get_RootDirectory() { }

	internal static FileAttributes Initialize(ref FileSystemEntry entry, DirectoryEntry directoryEntry, ReadOnlySpan<char> directory, ReadOnlySpan<char> rootDirectory, ReadOnlySpan<char> originalRootDirectory, Span<char> pathBuffer) { }

	private void set_Directory(ReadOnlySpan<char> value) { }

	private void set_OriginalRootDirectory(ReadOnlySpan<char> value) { }

	private void set_RootDirectory(ReadOnlySpan<char> value) { }

	public string ToSpecifiedFullPath() { }

}

