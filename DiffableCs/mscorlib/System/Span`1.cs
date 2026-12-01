namespace System;

public struct Span`1
{
	internal readonly ByReference<T> _pointer; //Field offset: 0x0
	private readonly int _length; //Field offset: 0x0

	public static Span<T> Empty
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

	public Span`1(T[] array) { }

	public Span`1(T[] array, int start, int length) { }

	public Span`1(void* pointer, int length) { }

	internal Span`1(ref T ptr, int length) { }

	public void Clear() { }

	public void CopyTo(Span<T> destination) { }

	public override bool Equals(object obj) { }

	public void Fill(T value) { }

	public static Span<T> get_Empty() { }

	public bool get_IsEmpty() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public override int GetHashCode() { }

	public T GetPinnableReference() { }

	public static bool op_Equality(Span<T> left, Span<T> right) { }

	public static Span<T> op_Implicit(T[] array) { }

	public static ReadOnlySpan<T> op_Implicit(Span<T> span) { }

	public Span<T> Slice(int start) { }

	public Span<T> Slice(int start, int length) { }

	public T[] ToArray() { }

	public override string ToString() { }

	public bool TryCopyTo(Span<T> destination) { }

}

