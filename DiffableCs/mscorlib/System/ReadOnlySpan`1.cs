namespace System;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(SpanDebugView`1))]
[DefaultMember("Item")]
[IsByRefLike]
[IsReadOnly]
[NonVersionable]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct ReadOnlySpan`1
{
	internal readonly ByReference<T> _pointer; //Field offset: 0x0
	private readonly int _length; //Field offset: 0x0

	public static ReadOnlySpan<T> Empty
	{
		 get { } //Length: 12
	}

	public bool IsEmpty
	{
		[NonVersionable]
		 get { } //Length: 16
	}

	[IsReadOnly]
	public T Item
	{
		[Intrinsic]
		[NonVersionable]
		 get { } //Length: 64
	}

	public int Length
	{
		[NonVersionable]
		 get { } //Length: 8
	}

	public ReadOnlySpan`1(T[] array) { }

	public ReadOnlySpan`1(T[] array, int start, int length) { }

	[CLSCompliant(False)]
	public ReadOnlySpan`1(void* pointer, int length) { }

	internal ReadOnlySpan`1(ref T ptr, int length) { }

	public void CopyTo(Span<T> destination) { }

	[Obsolete("Equals() on ReadOnlySpan will always throw an exception. Use == instead.")]
	public override bool Equals(object obj) { }

	public static ReadOnlySpan<T> get_Empty() { }

	[NonVersionable]
	public bool get_IsEmpty() { }

	[Intrinsic]
	[NonVersionable]
	public T get_Item(int index) { }

	[NonVersionable]
	public int get_Length() { }

	[Obsolete("GetHashCode() on ReadOnlySpan will always throw an exception.")]
	public override int GetHashCode() { }

	public T GetPinnableReference() { }

	public static bool op_Equality(ReadOnlySpan<T> left, ReadOnlySpan<T> right) { }

	public static ReadOnlySpan<T> op_Implicit(T[] array) { }

	public static bool op_Inequality(ReadOnlySpan<T> left, ReadOnlySpan<T> right) { }

	public ReadOnlySpan<T> Slice(int start) { }

	public ReadOnlySpan<T> Slice(int start, int length) { }

	public T[] ToArray() { }

	public override string ToString() { }

	public bool TryCopyTo(Span<T> destination) { }

}

