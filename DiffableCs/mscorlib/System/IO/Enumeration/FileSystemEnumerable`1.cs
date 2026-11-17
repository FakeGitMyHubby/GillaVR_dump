namespace System.IO.Enumeration;

public class FileSystemEnumerable`1 : TResult, T
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <_fileNameBuffer>e__FixedBuffer
	{
		public char FixedElementField; //Field offset: 0x0

	}

	public delegate FindPredicate
	{

		public FindPredicate(object object, nint method) { }

		public virtual bool Invoke(ref FileSystemEntry entry) { }

	}

	public delegate FindTransform
	{

		public FindTransform(object object, nint method) { }

		public virtual TResult Invoke(ref FileSystemEntry entry) { }

	}

	private DelegateEnumerator<TResult> _enumerator; //Field offset: 0x0
	private readonly FindTransform<TResult> _transform; //Field offset: 0x0
	private readonly EnumerationOptions _options; //Field offset: 0x0
	private readonly string _directory; //Field offset: 0x0
	[CompilerGenerated]
	private FindPredicate<TResult> <ShouldIncludePredicate>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private FindPredicate<TResult> <ShouldRecursePredicate>k__BackingField; //Field offset: 0x0

	public FindPredicate<TResult> ShouldIncludePredicate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public FindPredicate<TResult> ShouldRecursePredicate
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FileSystemEnumerable`1(string directory, FindTransform<TResult> transform, EnumerationOptions options = null) { }

	[CompilerGenerated]
	public FindPredicate<TResult> get_ShouldIncludePredicate() { }

	[CompilerGenerated]
	public FindPredicate<TResult> get_ShouldRecursePredicate() { }

	public IEnumerator<TResult> GetEnumerator() { }

	[CompilerGenerated]
	public void set_ShouldIncludePredicate(FindPredicate<TResult> value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

