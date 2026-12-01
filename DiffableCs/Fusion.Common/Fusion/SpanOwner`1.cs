namespace Fusion;

internal struct SpanOwner`1
{
	private readonly object owner; //Field offset: 0x0
	private readonly Span<T> memory; //Field offset: 0x0

	public bool IsEmpty
	{
		 get { } //Length: 120
	}

	public T Item
	{
		 get { } //Length: 136
	}

	public int Length
	{
		 get { } //Length: 120
	}

	public Span<T> Span
	{
		 get { } //Length: 12
	}

	public SpanOwner`1(Span<T> span) { }

	public SpanOwner`1(Span<T> span, int length) { }

	public SpanOwner`1(int minBufferSize, bool exactSize = null) { }

	public void Dispose() { }

	public bool get_IsEmpty() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public Span<T> get_Span() { }

	public T GetPinnableReference() { }

	public static SpanOwner<T> op_Implicit(Span<T> span) { }

	public override string ToString() { }

}

