namespace System.IO.Enumeration;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct FileSystemEntry
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"First", "FirstLength", "Second", "SecondLength", "HasSeparator"})]
		public static SpanAction<char, ValueTuple<nint, int, nint, int, bool>> <>9__56_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"First", "FirstLength", "Second", "SecondLength", "Third", "ThirdLength", "FirstHasSeparator", "ThirdHasSeparator", null})]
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
	[FixedBuffer(typeof(char), 256)]
	private <_fileNameBuffer>e__FixedBuffer _fileNameBuffer; //Field offset: 0xB8
	private FileAttributes _initialAttributes; //Field offset: 0x2B8
	[CompilerGenerated]
	private ReadOnlySpan<char> <Directory>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private ReadOnlySpan<char> <RootDirectory>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private ReadOnlySpan<char> <OriginalRootDirectory>k__BackingField; //Field offset: 0x2E0

	public FileAttributes Attributes
	{
		 get { } //Length: 72
	}

	public ReadOnlySpan<char> Directory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 16
		[CompilerGenerated]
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
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 16
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public ReadOnlySpan<char> RootDirectory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 16
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public FileAttributes get_Attributes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ReadOnlySpan<char> get_Directory() { }

	public ReadOnlySpan<char> get_FileName() { }

	private ReadOnlySpan<char> get_FullPath() { }

	public bool get_IsDirectory() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ReadOnlySpan<char> get_OriginalRootDirectory() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ReadOnlySpan<char> get_RootDirectory() { }

	internal static FileAttributes Initialize(ref FileSystemEntry entry, DirectoryEntry directoryEntry, ReadOnlySpan<char> directory, ReadOnlySpan<char> rootDirectory, ReadOnlySpan<char> originalRootDirectory, Span<char> pathBuffer) { }

	[CompilerGenerated]
	private void set_Directory(ReadOnlySpan<char> value) { }

	[CompilerGenerated]
	private void set_OriginalRootDirectory(ReadOnlySpan<char> value) { }

	[CompilerGenerated]
	private void set_RootDirectory(ReadOnlySpan<char> value) { }

	public string ToSpecifiedFullPath() { }

}

