namespace System;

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
		 get { } //Length: 16
	}

	public T Item
	{
		 get { } //Length: 64
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public ReadOnlySpan`1(T[] array) { }

	public ReadOnlySpan`1(T[] array, int start, int length) { }

	public ReadOnlySpan`1(void* pointer, int length) { }

	internal ReadOnlySpan`1(ref T ptr, int length) { }

	public void CopyTo(Span<T> destination) { }

	public override bool Equals(object obj) { }

	public static ReadOnlySpan<T> get_Empty() { }

	public bool get_IsEmpty() { }

	public T get_Item(int index) { }

	public int get_Length() { }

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

