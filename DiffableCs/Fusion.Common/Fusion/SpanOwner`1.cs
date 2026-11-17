namespace Fusion;

[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct SpanOwner`1
{
	[CanBeNull]
	private readonly object owner; //Field offset: 0x0
	private readonly Span<T> memory; //Field offset: 0x0

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 120
	}

	public T Item
	{
		[IsReadOnly]
		 get { } //Length: 136
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 120
	}

	public Span<T> Span
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	public SpanOwner`1(Span<T> span) { }

	public SpanOwner`1(Span<T> span, int length) { }

	public SpanOwner`1(int minBufferSize, bool exactSize = null) { }

	public void Dispose() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	[IsReadOnly]
	public T get_Item(int index) { }

	[IsReadOnly]
	public int get_Length() { }

	[IsReadOnly]
	public Span<T> get_Span() { }

	[EditorBrowsable(1)]
	[IsReadOnly]
	public T GetPinnableReference() { }

	public static SpanOwner<T> op_Implicit(Span<T> span) { }

	[IsReadOnly]
	public override string ToString() { }

}

