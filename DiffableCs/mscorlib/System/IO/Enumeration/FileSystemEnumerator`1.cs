namespace System.IO.Enumeration;

public abstract class FileSystemEnumerator`1 : CriticalFinalizerObject, IEnumerable<ProBuilderMesh>, T, IEnumerable<Product>
{
	private readonly string _originalRootDirectory; //Field offset: 0x0
	private readonly string _rootDirectory; //Field offset: 0x0
	private readonly EnumerationOptions _options; //Field offset: 0x0
	private readonly object _lock; //Field offset: 0x0
	private string _currentPath; //Field offset: 0x0
	private nint _directoryHandle; //Field offset: 0x0
	private bool _lastEntryFound; //Field offset: 0x0
	private Queue<string> _pending; //Field offset: 0x0
	private DirectoryEntry _entry; //Field offset: 0x0
	private TResult _current; //Field offset: 0x0
	private char[] _pathBuffer; //Field offset: 0x0
	private byte[] _entryBuffer; //Field offset: 0x0

	public TResult Current
	{
		 get { } //Length: 8
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 8
	}

	public FileSystemEnumerator`1(string directory, EnumerationOptions options = null) { }

	private void CloseDirectoryHandle() { }

	protected virtual bool ContinueOnError(int error) { }

	private nint CreateDirectoryHandle(string path, bool ignoreNotFound = null) { }

	private bool DequeueNextDirectory() { }

	private void DirectoryFinished() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	private void FindNextEntry() { }

	private void FindNextEntry(byte* entryBufferPtr, int bufferLength) { }

	public TResult get_Current() { }

	private bool InternalContinueOnError(ErrorInfo info, bool ignoreNotFound = null) { }

	private void InternalDispose(bool disposing) { }

	private static bool IsAccessError(ErrorInfo info) { }

	private static bool IsDirectoryNotFound(ErrorInfo info) { }

	public bool MoveNext() { }

	protected virtual void OnDirectoryFinished(ReadOnlySpan<char> directory) { }

	public void Reset() { }

	protected virtual bool ShouldIncludeEntry(ref FileSystemEntry entry) { }

	protected virtual bool ShouldRecurseIntoEntry(ref FileSystemEntry entry) { }

	private object System.Collections.IEnumerator.get_Current() { }

	protected abstract TResult TransformEntry(ref FileSystemEntry entry) { }

}

